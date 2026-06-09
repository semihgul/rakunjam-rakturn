using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TurnManager : MonoBehaviour
{
    public enum TurnState
    {
        Idle,
        RoundStart,
        TurnStart,
        PlanningPhase,
        ReactionPhase,
        ResolutionPhase,
        TurnEnd,
        GameOver
    }

    public TurnState currentState = TurnState.Idle;
    public float planningTimeLimit = 30f;
    public float planningTimer;
    public float reactionTimeLimit = 20f;
    [HideInInspector] public float reactionTimer;

    public List<CharacterEntity> allCharacters = new List<CharacterEntity>();
    public List<CharacterEntity> turnQueue = new List<CharacterEntity>();

    [Header("SFX")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip reflectSfx;
    [SerializeField] private AudioClip[] CardPlaySfxs;

    private ActionCommand currentResolvingAction;
    private CharacterEntity currentReactionTarget;
    private int currentReactionTargetIndex = 0;
    public bool waitingForReaction = false;
    private SO_Card reactionCardSelected = null;

    private CharacterEntity _activeCharacter;

    public CharacterEntity ActiveCharacter
    {
        get
        {
            if (currentState == TurnState.ReactionPhase && currentReactionTarget != null)
                return currentReactionTarget;
            return _activeCharacter;
        }
    }

    void Start()
    {
        EvntManager.StartListening("BattleDataReady", FetchCharacters);
    }

    void FetchCharacters()
    {
        // Multiplayer modundaysak (NetTurnManager varsa), singleplayer TurnManager'ı devre dışı bırak
        if (FindObjectsByType<NetTurnManager>(FindObjectsInactive.Include).Length > 0)
        {
            Debug.Log("[TurnManager] Multiplayer modu algılandı! Single-player TurnManager devre dışı bırakılıyor.");
            this.enabled = false;
            return;
        }

        allCharacters = new List<CharacterEntity>(FindObjectsByType<CharacterEntity>(FindObjectsInactive.Include));
        Debug.Log($"[TurnManager] Fetched {allCharacters.Count} characters automatically.");
        
        StartRound();
    }

    public void StartRound()
    {
        if (CheckGameOver()) return;

        currentState = TurnState.RoundStart;
        Debug.Log("--- ROUND START ---");
        EvntManager.TriggerEvent("OnChatMessageReceived", "--- ROUND START ---");

        turnQueue.Clear();
        foreach (var c in allCharacters)
        {
            if (c.currentHealth > 0)
            {
                turnQueue.Add(c);
                c.ResetTurnModifiers(); // Raund başı herkesin buff/modifier'ı sıfırlanır
            }
        }

        // Sıralama (Player önce) - istersen speed stat vb de eklenebilir.
        turnQueue.Sort((a, b) => a.isPlayer.CompareTo(b.isPlayer) * -1); 
        
        EvntManager.TriggerEvent("RoundStarted"); // UI'a yeni raund başladı bilgisini gönder (Kartları yenilemek için kullanılabilir)

        NextTurn();
    }

    private void NextTurn()
    {
        if (CheckGameOver()) return;

        turnQueue.RemoveAll(c => c.currentHealth <= 0);

        if (turnQueue.Count == 0)
        {
            StartRound(); // Herkes sırasını savdıysa yeni raund
            return;
        }

        _activeCharacter = turnQueue[0];
        turnQueue.RemoveAt(0);

        if (_activeCharacter.currentHealth <= 0)
        {
            NextTurn(); 
            return;
        }

        currentState = TurnState.TurnStart;
        Debug.Log($"Turn Start: {_activeCharacter.name}'s turn.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{_activeCharacter.name}'s turn.");
        
        _activeCharacter.hasPlayedCardThisTurn = false; // Kendi sırasında henüz kart oynamadı
        
        if (_activeCharacter.isSilenced)
        {
            Debug.Log($"{_activeCharacter.name} is silenced! Skipping turn.");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"{_activeCharacter.name} is silenced, skipping turn.");
            EndTurn();
            return;
        }

        if (!HasPlayableCards(_activeCharacter))
        {
            Debug.Log($"{_activeCharacter.name} has no playable cards! Skipping turn.");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"{_activeCharacter.name} has no playable cards, skipping turn.");
            EndTurn();
            return;
        }

        StartPlanningPhase();
    }

    private void StartPlanningPhase()
    {
        currentState = TurnState.PlanningPhase;
        planningTimer = planningTimeLimit;
        currentResolvingAction = null;
        Debug.Log($"Planning Phase: {_activeCharacter.name} has {planningTimer}s to play.");
    }

    void Update()
    {
        if (currentState == TurnState.PlanningPhase)
        {
            planningTimer -= Time.deltaTime;
            if (planningTimer <= 0)
            {
                Debug.Log($"Time up for {_activeCharacter.name}. Skipping turn.");
                EvntManager.TriggerEvent("OnChatMessageReceived", $"{_activeCharacter.name} ran out of time, skipping turn.");
                EndTurn();
            }
        }
    }

    public void LockInCard(CharacterEntity caster, SO_Card card, List<CharacterEntity> targets)
    {
        if (currentState != TurnState.PlanningPhase) return;
        if (caster != _activeCharacter) return; // Sadece o anki oyuncu kart oynayabilir
        if (caster.hasPlayedCardThisTurn) return;

        if (card.cardType == CardType.Reflect || card.cardType == CardType.Randomize)
        {
            Debug.LogWarning("Reflect/Randomize can only be played as reactions!");
            return;
        }

        currentResolvingAction = new ActionCommand(caster, card, targets);
        caster.hasPlayedCardThisTurn = true;

        if (card.isConsumable)
        {
            caster.hand.Remove(card);
        }

        Debug.Log($"{caster.name} locked in {card.cardName}");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name} played {card.cardName}.");
        PlayRandomCardSfx();
        currentState = TurnState.ResolutionPhase;
        StartCoroutine(ResolveActionProcess());
    }

    private IEnumerator ResolveActionProcess()
    {
        if (currentResolvingAction == null)
        {
            EndTurn();
            yield break;
        }

        // Kartın uçma animasyonunu bekle (Player veya AI)
        yield return new WaitForSeconds(1f);

        for (currentReactionTargetIndex = 0; currentReactionTargetIndex < currentResolvingAction.targets.Count; currentReactionTargetIndex++)
        {
            if (currentResolvingAction.card == null) 
            {
                // Kart daha önceki bir hedefin Reflect reaksiyonuyla iptal edildiyse döngüden çık
                break; 
            }

            currentReactionTarget = currentResolvingAction.targets[currentReactionTargetIndex];

            if (currentReactionTarget.currentHealth <= 0) continue;

            yield return StartCoroutine(HandleReactionPhase());
            
            if (currentResolvingAction.card == null) 
            {
                // Reaction Reflect atmışsa orijinal kart null yapılmış olabilir
                continue; 
            }

            // Randomize atıldıysa hedef değişmiş olabilir
            currentReactionTarget = currentResolvingAction.targets[currentReactionTargetIndex];
            
            currentResolvingAction.card.ApplyEffect(currentResolvingAction.caster, currentReactionTarget, this);

            yield return new WaitForSeconds(1f); // visual delay
        }

        EndTurn();
    }

    private IEnumerator HandleReactionPhase()
    {
        // Saldıran kendine saldırmıyorsa ve hedefin canı varsa reaksiyon bekle
        if (currentReactionTarget != currentResolvingAction.caster && currentReactionTarget.currentHealth > 0)
        {
            if (!HasReactionCards(currentReactionTarget))
            {
                yield break; // Elinde reaksiyon kartı yoksa pas geç
            }

            currentState = TurnState.ReactionPhase;
            waitingForReaction = true;
            reactionCardSelected = null;

            Debug.Log($"{currentReactionTarget.name}, you are targeted by {currentResolvingAction.card.cardName}! Do you want to react? ({reactionTimeLimit} saniye)");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"{currentReactionTarget.name} was targeted with {currentResolvingAction.card.cardName}! {reactionTimeLimit:F0} seconds to react.");
            
            AIController ai = currentReactionTarget.GetComponent<AIController>();
            if (ai != null)
            {
                yield return StartCoroutine(ai.DecideReaction());
            }
            else
            {
                reactionTimer = reactionTimeLimit;
                while (waitingForReaction && reactionTimer > 0)
                {
                    reactionTimer -= Time.deltaTime;
                    yield return null;
                }
            }

            if (reactionCardSelected != null)
            {
                Debug.Log($"{currentReactionTarget.name} reacted with {reactionCardSelected.cardName}!");
                EvntManager.TriggerEvent("OnChatMessageReceived", $"{currentReactionTarget.name} reacted with {reactionCardSelected.cardName}!");
                PlayRandomCardSfx();
                
                // Reaction kartını elden çıkar
                currentReactionTarget.hand.Remove(reactionCardSelected);
                Debug.Log($"{currentReactionTarget.name} kalan kart: {currentReactionTarget.hand.Count}");
                
                if (reactionCardSelected.cardType == CardType.Reflect)
                {
                    if (sfxSource != null && reflectSfx != null)
                        sfxSource.PlayOneShot(reflectSfx);
                    currentResolvingAction.card.ApplyReflectedEffect(currentResolvingAction.caster, currentReactionTarget, this);
                    currentResolvingAction.card = null; // Orijinal kartı iptal et
                }
                else if (reactionCardSelected.cardType == CardType.Randomize)
                {
                    CharacterEntity newTarget = GetRandomAliveCharacter(currentReactionTarget);
                    Debug.Log($"Target randomized to {newTarget.name}!");
                    EvntManager.TriggerEvent("OnChatMessageReceived", $"Target was randomly changed to {newTarget.name}!");
                    currentResolvingAction.targets[currentReactionTargetIndex] = newTarget;
                }
            }
            else
            {
                Debug.Log($"{currentReactionTarget.name} chose not to react.");
                EvntManager.TriggerEvent("OnChatMessageReceived", $"{currentReactionTarget.name} did not react.");
            }

            currentState = TurnState.ResolutionPhase;
        }
    }

    public void SubmitReaction(SO_Card reactionCard)
    {
        if (currentState == TurnState.ReactionPhase && waitingForReaction)
        {
            reactionCardSelected = reactionCard;
            waitingForReaction = false;
        }
    }

    public void PassReaction()
    {
        if (currentState == TurnState.ReactionPhase && waitingForReaction)
        {
            waitingForReaction = false;
        }
    }

    private void EndTurn()
    {
        currentState = TurnState.TurnEnd;
        Debug.Log($"Turn Ended.");
        NextTurn();
    }

    private void PlayRandomCardSfx()
    {
        if (sfxSource == null || CardPlaySfxs == null || CardPlaySfxs.Length == 0) return;
        AudioClip clip = CardPlaySfxs[Random.Range(0, CardPlaySfxs.Length)];
        if (clip != null) sfxSource.PlayOneShot(clip);
    }

    private CharacterEntity GetRandomAliveCharacter(CharacterEntity exclude)
    {
        List<CharacterEntity> pool = new List<CharacterEntity>();
        foreach (var c in allCharacters)
        {
            if (c != exclude && c.currentHealth > 0) pool.Add(c);
        }
        if (pool.Count == 0) return exclude;
        return pool[Random.Range(0, pool.Count)];
    }

    private bool HasPlayableCards(CharacterEntity entity)
    {
        foreach (var card in entity.hand)
        {
            if (card.cardType == CardType.Attack || card.cardType == CardType.Race1 || card.cardType == CardType.Race2)
            {
                return true;
            }
        }
        return false;
    }

    private bool HasReactionCards(CharacterEntity entity)
    {
        foreach (var card in entity.hand)
        {
            if (card.cardType == CardType.Reflect || card.cardType == CardType.Randomize)
            {
                return true;
            }
        }
        return false;
    }

    private bool CheckGameOver()
    {
        List<CharacterEntity> alive = new List<CharacterEntity>();
        foreach (var c in allCharacters)
        {
            if (c.currentHealth > 0) alive.Add(c);
        }

        if (alive.Count <= 1)
        {
            currentState = TurnState.GameOver;
            if (alive.Count == 1)
            {
                Debug.Log($"<color=yellow>OYUN BİTTİ! Kazanan: {alive[0].name}</color>");
                EvntManager.TriggerEvent("OnChatMessageReceived", $"<color=yellow>GAME OVER! Winner: {alive[0].name}</color>");
            }
            else
            {
                Debug.Log($"<color=yellow>OYUN BİTTİ! Herkes öldü — Berabere!</color>");
                EvntManager.TriggerEvent("OnChatMessageReceived", "<color=yellow>GAME OVER! Everyone died — Draw!</color>");
            }
            EvntManager.TriggerEvent("GameOver");
            return true;
        }

        // Hiç kimsenin oynayacak kartı kalmadı mı?
        bool anyoneCanPlay = false;
        foreach (var c in alive)
        {
            if (HasPlayableCards(c))
            {
                anyoneCanPlay = true;
                break;
            }
        }

        if (!anyoneCanPlay)
        {
            currentState = TurnState.GameOver;
            CharacterEntity winner = alive[0];
            foreach (var c in alive)
            {
                if (c.currentHealth > winner.currentHealth) winner = c;
            }
            Debug.Log($"<color=yellow>TÜM KARTLAR BİTTİ! En çok HP: {winner.name} ({winner.currentHealth} HP) — Kazanan!</color>");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"<color=yellow>ALL CARDS USED! Winner: {winner.name} ({winner.currentHealth} HP)</color>");
            EvntManager.TriggerEvent("GameOver");
            return true;
        }

        return false;
    }
}
