using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

public class CharacterEntity : MonoBehaviour, IInteractable
{
    public enumCharacterType race;
    public bool isPlayer;
    public int maxHealth = 10;
    public int currentHealth;
    public Transform cardSpawnPoint;

    [Header("Effects")]
    public GameObject deathParticlePrefab;

    // Modifiers
    public int permanentDamageReduction = 0;
    public int damageTakenMultiplier = 1; // For Orc Berserk reflect

    // Turn specific buffs
    public bool hasSpikedVest = false;
    public bool isProtectedByPaladin = false;
    public CharacterEntity paladinProtector = null;
    public bool isSilenced = false; // From Mage Lightning

    public List<SO_Card> hand = new List<SO_Card>();
    public bool hasPlayedCardThisTurn = false;

    // Targeting highlight
    private bool isTargetHighlighted = false;
    private Vector3 originalScale;
    private bool scaleInitialized = false;

    public void Init()
    {
        currentHealth = maxHealth;
        ResetTurnModifiers();
    }

    public void ResetTurnModifiers()
    {
        hasSpikedVest = false;
        isProtectedByPaladin = false;
        paladinProtector = null;
        isSilenced = false;
        hasPlayedCardThisTurn = false;
    }

    void Update()
    {
        if (!scaleInitialized)
        {
            originalScale = transform.localScale;
            scaleInitialized = true;
        }

        // Targeting highlight: hafif scale up/down
        if (isTargetHighlighted)
        {
            Vector3 targetScale = originalScale * 1.08f;
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 10f);
        }
        else
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * 10f);
        }
    }

    public void TakeDamage(int amount, CharacterEntity attacker)
    {
        // Apply multipliers and reductions
        int finalDamage = (amount * damageTakenMultiplier) - permanentDamageReduction;
        if (finalDamage < 0) finalDamage = 0;

        if (isProtectedByPaladin && paladinProtector != null)
        {
            Debug.Log($"{name} is protected! {paladinProtector.name} takes the damage.");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"{name} was protected! {paladinProtector.name} took the damage.");
            paladinProtector.TakeDamageDirect(finalDamage);
            isProtectedByPaladin = false; // Protects against one attack
            return;
        }

        if (hasSpikedVest && attacker != null && attacker != this)
        {
            Debug.Log($"{name} has Spiked Vest! Reflecting {finalDamage} damage back to {attacker.name}.");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"{name}'s spiked vest! {finalDamage} damage reflected back to {attacker.name}.");
            attacker.TakeDamageDirect(finalDamage);
            return; // Doesn't take damage themselves
        }

        TakeDamageDirect(finalDamage);
    }

    public void TakeDamageDirect(int amount)
    {
        currentHealth -= amount;
        if (currentHealth < 0) currentHealth = 0;
        Debug.Log($"{name} takes {amount} damage. Current Health: {currentHealth}");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{name} took {amount} damage. (HP: {currentHealth}/{maxHealth})");
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        Debug.Log($"{name} heals {amount}. Current Health: {currentHealth}");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{name} healed {amount} HP. (HP: {currentHealth}/{maxHealth})");
    }

    public void ModifyMaxHealth(int amount)
    {
        maxHealth += amount;
        if (maxHealth < 1) maxHealth = 1;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        Debug.Log($"{name} max health becomes {maxHealth}.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{name}'s max HP is now {maxHealth}.");
    }

    void Die()
    {
        Debug.Log($"{name} has died.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"<color=red>{name} died!</color>");

        if (deathParticlePrefab != null)
        {
            GameObject vfxInstance = Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
            Destroy(vfxInstance, 1f); // 31 saniye sonra sahneden temizle
        }

        isTargetHighlighted = false;
        foreach (var col in GetComponentsInChildren<Collider>(true))
            col.enabled = false;
        foreach (var r in GetComponentsInChildren<Renderer>(true))
            r.enabled = false;
    }

    public bool IsAlive => currentHealth > 0;

    // ========== IInteractable Implementation (Hedef Seçimi İçin) ==========

    public void OnHoverEnter()
    {
        if (!IsAlive) return;
        // Sadece targeting mode'dayken highlight yap
        BattleUIManager uiManager = FindObjectOfType<BattleUIManager>();
        if (uiManager != null && uiManager.IsInTargetingMode && !isPlayer)
        {
            isTargetHighlighted = true;
        }
    }

    public void OnHoverExit()
    {
        isTargetHighlighted = false;
    }

    public void OnClick()
    {
        if (!IsAlive) return;
        // Targeting mode'dayken bu entity'yi hedef olarak seç
        BattleUIManager uiManager = FindAnyObjectByType<BattleUIManager>();
        if (uiManager != null && uiManager.IsInTargetingMode)
        {
            uiManager.OnTargetSelected(this);
        }
    }
}
