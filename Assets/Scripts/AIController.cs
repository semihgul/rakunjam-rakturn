using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AIController : MonoBehaviour
{
    public CharacterEntity entity;
    public TurnManager turnManager;

    private bool hasLockedIn = false;
    private bool isPlanning = false;

    void Update()
    {
        if (turnManager == null || entity == null) return;
        if (turnManager.currentState == TurnManager.TurnState.GameOver) return;

        if (turnManager.currentState == TurnManager.TurnState.PlanningPhase && turnManager.ActiveCharacter == entity)
        {
            if (!isPlanning && !hasLockedIn && !entity.hasPlayedCardThisTurn && entity.hand.Count > 0)
            {
                StartCoroutine(PlanAction());
            }
        }
        else
        {
            isPlanning = false;
            hasLockedIn = false;
        }

        // Handle reactions
        if (turnManager.currentState == TurnManager.TurnState.ReactionPhase && turnManager.waitingForReaction)
        {
            // If this AI is the one being asked for a reaction (handled through TurnManager state conceptually)
            // But right now TurnManager waits globally. We need a way to know WHICH character is being asked.
            // In TurnManager, currentReactionTarget is the one being asked. Since TurnManager is managing it, we'd need to check if entity == target.
            // Actually, let's just make TurnManager expose it or add an event.
        }
    }

    private IEnumerator PlanAction()
    {
        isPlanning = true;
        
        // Wait random time between 5 and 10 seconds
        float waitTime = Random.Range(5f, 10f);
        
        // ensure we don't wait longer than the planning limit
        if (waitTime > turnManager.planningTimer - 1f)
        {
            waitTime = turnManager.planningTimer - 1f;
        }
        if (waitTime < 0) waitTime = 0.1f;

        yield return new WaitForSeconds(waitTime);

        if (turnManager.currentState == TurnManager.TurnState.PlanningPhase && !entity.hasPlayedCardThisTurn)
        {
            // Choose a random active card
            List<SO_Card> activeCards = new List<SO_Card>();
            foreach (var c in entity.hand)
            {
                if (c.cardType == CardType.Attack || c.cardType == CardType.Race1 || c.cardType == CardType.Race2)
                {
                    activeCards.Add(c);
                }
            }

            if (activeCards.Count > 0)
            {
                SO_Card chosenCard = activeCards[Random.Range(0, activeCards.Count)];
                
                // Choose target
                List<CharacterEntity> validTargets = new List<CharacterEntity>();
                if (chosenCard.targetType == CardTargetType.Self)
                {
                    validTargets.Add(entity);
                }
                else if (chosenCard.targetType == CardTargetType.SingleEnemy)
                {
                    foreach (var c in turnManager.allCharacters)
                    {
                        if (c != entity && c.currentHealth > 0) validTargets.Add(c);
                    }
                }
                else if (chosenCard.targetType == CardTargetType.AllEnemies)
                {
                    foreach (var c in turnManager.allCharacters)
                    {
                        if (c != entity && c.currentHealth > 0) validTargets.Add(c);
                    }
                }
                else
                {
                    // Any or SingleAllyOrSelf
                    foreach (var c in turnManager.allCharacters)
                    {
                        if (c.currentHealth > 0) validTargets.Add(c);
                    }
                }

                if (validTargets.Count > 0)
                {
                    List<CharacterEntity> selectedTargets = new List<CharacterEntity>();
                    
                    if (chosenCard.targetType == CardTargetType.AllEnemies)
                    {
                        selectedTargets.AddRange(validTargets);
                    }
                    else
                    {
                        selectedTargets.Add(validTargets[Random.Range(0, validTargets.Count)]);
                    }

                    int cardIndex = entity.hand.IndexOf(chosenCard);
                    
                    // 3D kart animasyonu: önce seçim (yukarı kalk), sonra desteye gönder
                    BattleUIManager uiManager = FindAnyObjectByType<BattleUIManager>();
                    if (uiManager != null && cardIndex >= 0)
                    {
                        yield return StartCoroutine(uiManager.AnimateEnemyCardPlay(entity, cardIndex));
                    }

                    turnManager.LockInCard(entity, chosenCard, selectedTargets);
                    hasLockedIn = true;
                }
            }
        }
        isPlanning = false;
    }

    public IEnumerator DecideReaction()
    {
        // Add artificial delay for AI reaction
        yield return new WaitForSeconds(1f);

        // Find a reaction card in hand
        List<SO_Card> reactionCards = new List<SO_Card>();
        foreach (var c in entity.hand)
        {
            if (c.cardType == CardType.Reflect || c.cardType == CardType.Randomize)
            {
                reactionCards.Add(c);
            }
        }

        if (reactionCards.Count > 0 && Random.value > 0.5f) // 50% chance to react if they have a card
        {
            SO_Card reaction = reactionCards[Random.Range(0, reactionCards.Count)];
            
            // Reaksiyon kartını animasyonla oyna
            BattleUIManager uiManager = FindAnyObjectByType<BattleUIManager>();
            if (uiManager != null)
            {
                int cardIndex = entity.hand.IndexOf(reaction);
                yield return StartCoroutine(uiManager.AnimateEnemyCardPlay(entity, cardIndex));
            }

            turnManager.SubmitReaction(reaction);
        }
        else
        {
            turnManager.PassReaction();
        }
    }
}
