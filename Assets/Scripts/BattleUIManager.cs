using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class BattleUIManager : MonoBehaviour
{
    public TurnManager turnManager;

    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI turnStateText;
    public TextMeshProUGUI selectedPlayerText;  // Seçilen oyuncunun adını gösterir
    public TextMeshProUGUI guideText;           // Oyuncuya yönlendirme mesajları gösterir

    [Header("Player Status")]
    public CharacterEntity playerEntity;
    public TextMeshProUGUI playerHealthText;

    [Header("Enemy Status")]
    public List<CharacterEntity> enemies;
    public List<TextMeshProUGUI> enemyHealthTexts;

    [Header("Card Placeholders (Player Hand)")]
    public List<GameObject> cardObjects;

    [Header("3D Card Spawning")]
    public GameObject cardPrefab;
    public Transform cardSpawnRoot; // Player kartlarının spawn noktası
    public float cardSpacing = 1.5f; // Kartlar arası mesafe
    private List<GameObject> spawnedCards = new List<GameObject>();

    [Header("Enemy Card Spawning")]
    public float enemyCardSpacing = 1.0f;
    // Her enemy entity'si için spawn edilen kartları tutarız
    private Dictionary<CharacterEntity, List<GameObject>> enemySpawnedCards = new Dictionary<CharacterEntity, List<GameObject>>();

    [Header("Deck (Oynanan kartlar buraya gider)")]
    public DeckController deckController;

    [Header("Health Bars")]
    public HealthBar healthBarPrefab;

    // ========== Targeting Mode State ==========
    private bool isInTargetingMode = false;
    private int selectedCardIndex = -1;
    private SO_Card selectedCard = null;

    // Tur değişimi takibi
    private TurnManager.TurnState previousState = TurnManager.TurnState.Idle;

    /// <summary>
    /// Dışarıdan targeting mode durumunu sorgulamak için.
    /// </summary>
    public bool IsInTargetingMode => isInTargetingMode;

    void Start()
    {
        EvntManager.StartListening("BattleDataReady", FetchEntities);
        EvntManager.StartListening("RoundStarted", OnNewPlanningPhase);
    }

    void FetchEntities()
    {
        CharacterEntity[] allEntities = FindObjectsByType<CharacterEntity>(FindObjectsInactive.Include);
        enemies.Clear();

        foreach (var entity in allEntities)
        {
            if (entity.isPlayer)
            {
                playerEntity = entity;
            }
            else
            {
                enemies.Add(entity);
            }
        }

        if (playerEntity != null && cardSpawnRoot == null)
        {
            if (playerEntity.cardSpawnPoint != null)
            {
                cardSpawnRoot = playerEntity.cardSpawnPoint;
            }
            else
            {
                Debug.LogWarning("[BattleUIManager] playerEntity.cardSpawnPoint is null! Creating a fallback spawn point in front of camera.");
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    GameObject fallbackRoot = new GameObject("FallbackCardSpawnRoot");
                    fallbackRoot.transform.SetParent(mainCam.transform);
                    fallbackRoot.transform.localPosition = new Vector3(0, -0.5f, 2f); // Kameranın biraz altı ve önü
                    fallbackRoot.transform.localRotation = Quaternion.identity;
                    cardSpawnRoot = fallbackRoot.transform;
                }
            }
        }

        Debug.Log($"[BattleUIManager] Fetched Player: {playerEntity?.name}, Enemies: {enemies.Count}");

        // Seçilen oyuncu adını göster
        if (selectedPlayerText != null && playerEntity != null)
        {
            selectedPlayerText.text = playerEntity.name;
        }

        SpawnHandCards3D();
        SpawnEnemyCards3D();
        SpawnHealthBars();
    }

    void SpawnHealthBars()
    {
        if (healthBarPrefab == null) return;

        Camera viewCam = Camera.main;
        if (playerEntity != null)
            Instantiate(healthBarPrefab).Init(playerEntity, viewCam);
        foreach (var enemy in enemies)
            if (enemy != null)
                Instantiate(healthBarPrefab).Init(enemy, viewCam);
        Debug.Log($"[BattleUIManager] Spawned health bars for player and {enemies.Count} enemies.");
    }

    public void SpawnHandCards3D()
    {
        // Varsa eski kartları sil
        foreach (var c in spawnedCards) { if (c != null) Destroy(c); }
        spawnedCards.Clear();

        if (playerEntity == null)
        {
            Debug.LogError("[BattleUIManager] SpawnHandCards3D: playerEntity is null!");
            return;
        }
        if (cardPrefab == null)
        {
            Debug.LogError("[BattleUIManager] SpawnHandCards3D: cardPrefab is null!");
            return;
        }
        if (cardSpawnRoot == null)
        {
            Debug.LogError("[BattleUIManager] SpawnHandCards3D: cardSpawnRoot is null!");
            return;
        }

        int cardCount = playerEntity.hand.Count;
        Debug.Log($"[BattleUIManager] SpawnHandCards3D: Ready to spawn {cardCount} cards.");

        float totalWidth = (cardCount - 1) * cardSpacing;
        float startOffset = -totalWidth / 2f;

        for (int i = 0; i < cardCount; i++)
        {
            float offset = startOffset + (i * cardSpacing);
            Vector3 worldPos = cardSpawnRoot.position + cardSpawnRoot.forward * offset;

            GameObject newCard = Instantiate(cardPrefab);
            newCard.transform.position = worldPos;
            newCard.transform.rotation = cardSpawnRoot.rotation * Quaternion.Euler(0, 180f, 0);

            CardController controller = newCard.GetComponent<CardController>();
            if (controller != null)
            {
                controller.SetupCard(playerEntity.hand[i], i);
            }

            spawnedCards.Add(newCard);
        }
    }

    /// <summary>
    /// Tüm enemy'lerin kartlarını 3D olarak spawn eder.
    /// </summary>
    public void SpawnEnemyCards3D()
    {
        // Eski enemy kartlarını sil
        foreach (var kvp in enemySpawnedCards)
        {
            foreach (var card in kvp.Value)
            {
                if (card != null) Destroy(card);
            }
        }
        enemySpawnedCards.Clear();

        if (cardPrefab == null) return;

        foreach (var enemy in enemies)
        {
            if (enemy == null) continue;

            Transform spawnPoint = enemy.cardSpawnPoint;
            if (spawnPoint == null)
            {
                // cardSpawnPoint yoksa enemy'nin kendi pozisyonunun biraz üstünü kullan
                Debug.LogWarning($"[BattleUIManager] Enemy {enemy.name} has no cardSpawnPoint, using fallback.");
                continue;
            }

            List<GameObject> cards = new List<GameObject>();
            int cardCount = enemy.hand.Count;
            float totalWidth = (cardCount - 1) * enemyCardSpacing;
            float startOffset = -totalWidth / 2f;

            for (int i = 0; i < cardCount; i++)
            {
                float offset = startOffset + (i * enemyCardSpacing);
                Vector3 worldPos = spawnPoint.position + spawnPoint.forward * offset;

                GameObject newCard = Instantiate(cardPrefab);
                newCard.transform.position = worldPos;
                newCard.transform.rotation = spawnPoint.rotation * Quaternion.Euler(0, 180f, 0);

                CardController controller = newCard.GetComponent<CardController>();
                if (controller != null)
                {
                    controller.SetupCard(enemy.hand[i], i);
                }

                cards.Add(newCard);
            }

            enemySpawnedCards[enemy] = cards;
        }
    }

    /// <summary>
    /// Enemy bir kart oynadığında bu metod çağrılır.
    /// Kartı 3D olarak desteye gönderir ve kalan kartları yeniden konumlandırır.
    /// </summary>
    public void OnEnemyCardPlayed(CharacterEntity enemy, int cardIndex)
    {
        if (deckController == null)
        {
            Debug.LogWarning("[BattleUIManager] OnEnemyCardPlayed: deckController is null!");
            return;
        }
        if (!enemySpawnedCards.ContainsKey(enemy))
        {
            Debug.LogWarning($"[BattleUIManager] OnEnemyCardPlayed: enemy {enemy.name} not found in enemySpawnedCards!");
            return;
        }

        var cards = enemySpawnedCards[enemy];
        if (cardIndex < 0 || cardIndex >= cards.Count)
        {
            Debug.LogWarning($"[BattleUIManager] OnEnemyCardPlayed: cardIndex {cardIndex} out of range (count: {cards.Count})");
            return;
        }

        GameObject playedCardObj = cards[cardIndex];
        CardController cc = playedCardObj.GetComponent<CardController>();
        if (cc != null)
        {
            cc.PlayToDeck(deckController);
        }

        // Kartı listeden çıkar
        cards.RemoveAt(cardIndex);

        // Kalan kartları yeniden konumlandır (boşluğu kapat)
        RepositionEnemyCards(enemy);
    }

    /// <summary>
    /// Enemy kart oynamasını iki aşamalı animasyonla gösterir:
    /// 1. Kart yukarı kalkar (seçim animasyonu) — 0.8 saniye
    /// 2. Kart desteye uçar
    /// AIController coroutine'i tarafından çağrılır.
    /// </summary>
    public IEnumerator AnimateEnemyCardPlay(CharacterEntity enemy, int cardIndex)
    {
        if (!enemySpawnedCards.ContainsKey(enemy))
        {
            Debug.LogWarning($"[BattleUIManager] AnimateEnemyCardPlay: enemy {enemy.name} not found!");
            yield break;
        }

        var cards = enemySpawnedCards[enemy];
        if (cardIndex < 0 || cardIndex >= cards.Count)
        {
            Debug.LogWarning($"[BattleUIManager] AnimateEnemyCardPlay: cardIndex {cardIndex} out of range!");
            yield break;
        }

        GameObject cardObj = cards[cardIndex];
        CardController cc = cardObj.GetComponent<CardController>();

        if (cc == null)
        {
            Debug.LogWarning("[BattleUIManager] AnimateEnemyCardPlay: CardController not found!");
            yield break;
        }

        // Aşama 1: Kart yukarı kalksın (seçim animasyonu)
        cc.SetSelected(true);
        Debug.Log($"[BattleUIManager] {enemy.name} kartını seçti: {cc.cardData?.cardName}");

        yield return new WaitForSeconds(0.8f);

        // Aşama 2: Kart desteye uçsun
        if (deckController != null)
        {
            cc.PlayToDeck(deckController);
        }
        else
        {
            Debug.LogWarning("[BattleUIManager] AnimateEnemyCardPlay: deckController is null!");
        }

        // Biraz bekle — uçuş animasyonu görülsün
        yield return new WaitForSeconds(0.5f);

        // Kartı listeden çıkar ve kalan kartları yeniden konumlandır
        if (enemySpawnedCards.ContainsKey(enemy))
        {
            var updatedCards = enemySpawnedCards[enemy];
            if (updatedCards.Contains(cardObj))
            {
                updatedCards.Remove(cardObj);
                RepositionEnemyCards(enemy);
            }
        }
    }

    /// <summary>
    /// Bir enemy'nin kalan kartlarını yeniden konumlandırır (boşluğu kapatır).
    /// </summary>
    private void RepositionEnemyCards(CharacterEntity enemy)
    {
        if (!enemySpawnedCards.ContainsKey(enemy)) return;

        var cards = enemySpawnedCards[enemy];
        Transform spawnPoint = enemy.cardSpawnPoint;
        if (spawnPoint == null || cards.Count == 0) return;

        float totalWidth = (cards.Count - 1) * enemyCardSpacing;
        float startOffset = -totalWidth / 2f;

        for (int i = 0; i < cards.Count; i++)
        {
            float offset = startOffset + (i * enemyCardSpacing);
            Vector3 newPos = spawnPoint.position + spawnPoint.forward * offset;

            CardController controller = cards[i].GetComponent<CardController>();
            if (controller != null)
            {
                controller.SetNewHomePosition(newPos);
                controller.cardIndexInHand = i; // Index güncelle
            }
        }
    }

    void Update()
    {
        if (turnManager != null)
        {
            // Turn state text güncelle
            if (isInTargetingMode)
            {
                turnStateText.text = "SELECT TARGET";
            }
            else
            {
                turnStateText.text = turnManager.currentState.ToString();
            }

            if (turnManager.currentState == TurnManager.TurnState.PlanningPhase)
            {
                if (isInTargetingMode)
                {
                    timerText.text = "SELECT TARGET (Right-click = Cancel)";
                }
                else
                {
                    timerText.text = Mathf.CeilToInt(turnManager.planningTimer).ToString();
                }
            }
            else if (turnManager.currentState == TurnManager.TurnState.ReactionPhase)
            {
                // Targeting mode'u iptal et (eğer resolution başlamışsa)
                if (isInTargetingMode) CancelTargeting();

                if (turnManager.waitingForReaction && !playerEntity.hasPlayedCardThisTurn)
                {
                    int secondsLeft = Mathf.CeilToInt(turnManager.reactionTimer);
                    timerText.text = $"REACT! {secondsLeft}s";
                }
                else
                {
                    timerText.text = "WAITING...";
                }
            }
            else
            {
                // Idle veya Resolution — targeting mode kapalı olmalı
                if (isInTargetingMode) CancelTargeting();
                timerText.text = "--";
            }
        }

        UpdateHealthUI();
        UpdateGuideText();

        // State takibini güncelle
        if (turnManager != null)
        {
            previousState = turnManager.currentState;
        }
    }

    /// <summary>
    /// Yeni planlama fazı başladığında kartları yeniden spawn eder.
    /// Sınırsız kartlar (isConsumable=false) böylece geri gelir.
    /// </summary>
    private void OnNewPlanningPhase()
    {
        Debug.Log("[BattleUIManager] Yeni tur: kartlar yeniden spawn ediliyor.");

        // Desteyi temizle (oynanan kartları kaldır)
        if (deckController != null)
        {
            deckController.ClearDeck();
        }

        // Tüm kartları yeniden spawn et
        SpawnHandCards3D();
        SpawnEnemyCards3D();
    }

    void UpdateHealthUI()
    {
        if (playerEntity != null && playerHealthText != null)
        {
            playerHealthText.text = $"{playerEntity.name} HP: {playerEntity.currentHealth}/{playerEntity.maxHealth}";
        }

        for (int i = 0; i < enemies.Count; i++)
        {
            if (i < enemyHealthTexts.Count && enemies[i] != null)
            {
                enemyHealthTexts[i].text = $"{enemies[i].name} HP: {enemies[i].currentHealth}/{enemies[i].maxHealth}";
            }
        }
    }

    /// <summary>
    /// Oyuncuya yönlendirme mesajı gösterir (duruma göre güncellenir).
    /// </summary>
    void UpdateGuideText()
    {
        if (guideText == null || turnManager == null) return;

        if (turnManager.currentState == TurnManager.TurnState.GameOver)
        {
            guideText.text = "GAME OVER!";
            return;
        }

        if (turnManager.currentState == TurnManager.TurnState.RoundStart)
        {
            guideText.text = "New Round Starting...";
            return;
        }

        if (turnManager.currentState == TurnManager.TurnState.PlanningPhase)
        {
            if (turnManager.ActiveCharacter != playerEntity)
            {
                guideText.text = $"Waiting for {turnManager.ActiveCharacter?.name}'s turn...";
            }
            else
            {
                if (playerEntity.hand.Count == 0)
                {
                    guideText.text = "You're out of cards! Waiting for end of turn...";
                }
                else if (isInTargetingMode)
                {
                    guideText.text = $"{selectedCard.cardName} selected — look at an enemy and click!\nRight-click: Cancel";
                }
                else
                {
                    guideText.text = $"YOUR TURN! Pick a card and play it! ({playerEntity.hand.Count} cards left)";
                }
            }
        }
        else if (turnManager.currentState == TurnManager.TurnState.ReactionPhase)
        {
            if (turnManager.ActiveCharacter == playerEntity && turnManager.waitingForReaction)
            {
                guideText.text = "Incoming attack! Play a Reflect or Randomize card, or wait.";
            }
            else
            {
                guideText.text = $"{turnManager.ActiveCharacter?.name} is thinking about their reaction...";
            }
        }
        else if (turnManager.currentState == TurnManager.TurnState.ResolutionPhase)
        {
            guideText.text = "Resolving cards...";
        }
        else
        {
            guideText.text = "";
        }
    }

    // ========== Kart Tıklama & Targeting Mode ==========

    /// <summary>
    /// Karta tıklandığında çağrılır. Kart tipine göre direkt oynar ya da targeting mode'a girer.
    /// </summary>
    public void OnCardClicked(int cardIndex)
    {
        if (turnManager.ActiveCharacter != playerEntity)
        {
            Debug.Log("[BattleUIManager] Sıra sende değil veya reaksiyon beklenmiyor!");
            return;
        }

        if (cardIndex < 0 || cardIndex >= playerEntity.hand.Count) return;

        // Eğer zaten targeting mode'daysak ve aynı karta tıklarsa → iptal
        if (isInTargetingMode && selectedCardIndex == cardIndex)
        {
            CancelTargeting();
            return;
        }

        // Eğer zaten targeting mode'daysak ve farklı karta tıklarsa → eski seçimi iptal, yeni kart seç
        if (isInTargetingMode)
        {
            CancelTargeting();
        }

        SO_Card clickedCard = playerEntity.hand[cardIndex];

        if (turnManager.currentState == TurnManager.TurnState.PlanningPhase)
        {
            if (clickedCard.cardType == CardType.Reflect || clickedCard.cardType == CardType.Randomize)
            {
                Debug.Log("Cannot play reaction card during planning phase!");
                return;
            }

            // Kart tipine göre hedef belirleme
            if (clickedCard.targetType == CardTargetType.Self)
            {
                // Self kartları: otomatik hedef kendisi, direkt oyna
                List<CharacterEntity> targets = new List<CharacterEntity> { playerEntity };
                PlayCard(cardIndex, clickedCard, targets);
            }
            else if (clickedCard.targetType == CardTargetType.AllEnemies)
            {
                // AllEnemies kartları: otomatik hedef tüm düşmanlar, direkt oyna
                List<CharacterEntity> targets = new List<CharacterEntity>(enemies);
                PlayCard(cardIndex, clickedCard, targets);
            }
            else if (clickedCard.targetType == CardTargetType.SingleEnemy)
            {
                // SingleEnemy: Targeting Mode'a gir
                EnterTargetingMode(cardIndex, clickedCard);
            }
            else
            {
                // Any veya diğer tipler: Targeting Mode'a gir
                EnterTargetingMode(cardIndex, clickedCard);
            }
        }
        else if (turnManager.currentState == TurnManager.TurnState.ReactionPhase)
        {
            if (turnManager.ActiveCharacter == playerEntity && turnManager.waitingForReaction)
            {
                if (clickedCard.cardType == CardType.Reflect || clickedCard.cardType == CardType.Randomize)
                {
                    // Reaksiyon kartını desteye oyna
                    if (deckController != null && cardIndex < spawnedCards.Count)
                    {
                        CardController cc = spawnedCards[cardIndex].GetComponent<CardController>();
                        if (cc != null) cc.PlayToDeck(deckController);

                        spawnedCards.RemoveAt(cardIndex);
                        RepositionPlayerCards();
                    }

                    turnManager.SubmitReaction(clickedCard);
                }
            }
        }
    }

    /// <summary>
    /// Targeting mode'a gir — kart seçili durumda kalır, player düşmanı seçmeli.
    /// </summary>
    private void EnterTargetingMode(int cardIndex, SO_Card card)
    {
        isInTargetingMode = true;
        selectedCardIndex = cardIndex;
        selectedCard = card;

        // Seçilen kartı "selected" state'ine al
        if (cardIndex < spawnedCards.Count)
        {
            CardController cc = spawnedCards[cardIndex].GetComponent<CardController>();
            if (cc != null) cc.SetSelected(true);
        }

        Debug.Log($"[BattleUIManager] Targeting Mode: {card.cardName} seçildi. Hedef seç veya sağ tıkla iptal et.");
    }

    /// <summary>
    /// Targeting mode'u iptal et — kart geri yerine döner.
    /// Sağ tık ile veya phase değişiminde çağrılır.
    /// </summary>
    public void CancelTargeting()
    {
        if (!isInTargetingMode) return;

        // Seçili kartın selected state'ini kapat
        if (selectedCardIndex >= 0 && selectedCardIndex < spawnedCards.Count)
        {
            CardController cc = spawnedCards[selectedCardIndex].GetComponent<CardController>();
            if (cc != null) cc.SetSelected(false);
        }

        isInTargetingMode = false;
        selectedCardIndex = -1;
        selectedCard = null;

        Debug.Log("[BattleUIManager] Targeting iptal edildi.");
    }

    /// <summary>
    /// Targeting mode'dayken bir hedef seçildiğinde çağrılır.
    /// CharacterEntity.OnClick() tarafından çağrılır.
    /// </summary>
    public void OnTargetSelected(CharacterEntity target)
    {
        if (!isInTargetingMode || selectedCard == null) return;

        // Geçerli hedef kontrolü
        if (selectedCard.targetType == CardTargetType.SingleEnemy && target == playerEntity)
        {
            Debug.Log("[BattleUIManager] SingleEnemy kartı kendine oynananamaz!");
            return;
        }

        List<CharacterEntity> targets = new List<CharacterEntity> { target };
        PlayCard(selectedCardIndex, selectedCard, targets);
    }

    /// <summary>
    /// Kartı oyna: TurnManager'a lock in et, 3D kartı masaya gönder, targeting mode'u kapat.
    /// </summary>
    private void PlayCard(int cardIndex, SO_Card card, List<CharacterEntity> targets)
    {
        // Targeting mode'u kapat (eğer aktifse)
        if (isInTargetingMode)
        {
            // Seçili kartın selected state'ini kapat
            if (selectedCardIndex >= 0 && selectedCardIndex < spawnedCards.Count)
            {
                CardController cc = spawnedCards[selectedCardIndex].GetComponent<CardController>();
                if (cc != null) cc.SetSelected(false);
            }
            isInTargetingMode = false;
            selectedCardIndex = -1;
            selectedCard = null;
        }

        // TurnManager'a kartı kilitle
        turnManager.LockInCard(playerEntity, card, targets);

        // Oynanan kartı desteye gönder
        if (deckController != null && cardIndex < spawnedCards.Count)
        {
            CardController cc = spawnedCards[cardIndex].GetComponent<CardController>();
            if (cc != null) cc.PlayToDeck(deckController);

            // Kartı listeden çıkar ve kalan kartları yeniden konumlandır
            spawnedCards.RemoveAt(cardIndex);
            RepositionPlayerCards();
        }

        string targetNames = "";
        foreach (var t in targets) targetNames += t.name + " ";
        Debug.Log($"[BattleUIManager] {card.cardName} oynandı! Hedefler: {targetNames}");
    }

    /// <summary>
    /// Player'ın kalan kartlarını yeniden konumlandırır (boşluğu kapatır).
    /// </summary>
    private void RepositionPlayerCards()
    {
        if (cardSpawnRoot == null || spawnedCards.Count == 0) return;

        float totalWidth = (spawnedCards.Count - 1) * cardSpacing;
        float startOffset = -totalWidth / 2f;

        for (int i = 0; i < spawnedCards.Count; i++)
        {
            float offset = startOffset + (i * cardSpacing);
            Vector3 newPos = cardSpawnRoot.position + cardSpawnRoot.forward * offset;

            CardController controller = spawnedCards[i].GetComponent<CardController>();
            if (controller != null)
            {
                controller.SetNewHomePosition(newPos);
                controller.cardIndexInHand = i; // Index güncelle
            }
        }
    }

    public void OnPassReactionClicked()
    {
        turnManager.PassReaction();
    }
}
