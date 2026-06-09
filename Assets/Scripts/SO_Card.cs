using UnityEngine;

public abstract class SO_Card : ScriptableObject
{
    [Header("Card Info")]
    public string cardName;
    [TextArea]
    public string cardDescription;
    public Texture2D cardFrontTexture;
    public Texture2D cardBackTexture;

    [Header("Mechanics")]
    public CardType cardType;
    public CardTargetType targetType;
    [Tooltip("false = sınırsız kullanılabilir (ör. BasicAttack)")]
    public bool isConsumable = true;

    // Standard application of the card
    public abstract void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager);
    
    // Application when the card is reflected back to the caster
    public abstract void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager);

    // ========== Multiplayer (Net) Methods ==========
    // We provide virtual methods so old cards don't break if not immediately implemented, 
    // but ideally all cards should override these for multiplayer.
    public virtual void ApplyEffectNet(NetCharacterEntity caster, NetCharacterEntity target, NetTurnManager turnManager)
    {
        Debug.LogWarning($"ApplyEffectNet not implemented for {cardName}!");
    }

    public virtual void ApplyReflectedEffectNet(NetCharacterEntity caster, NetCharacterEntity originalTarget, NetTurnManager turnManager)
    {
        Debug.LogWarning($"ApplyReflectedEffectNet not implemented for {cardName}!");
    }
}
