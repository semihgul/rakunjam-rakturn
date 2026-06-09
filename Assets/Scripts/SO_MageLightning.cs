using UnityEngine;

[CreateAssetMenu(fileName = "Mage_Lightning", menuName = "Cards/Mage/Lightning")]
public class SO_MageLightning : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        target.TakeDamage(1, caster);
        if (!target.hasPlayedCardThisTurn)
        {
            target.isSilenced = true;
            Debug.Log($"{target.name} is silenced for the turn!");
            EvntManager.TriggerEvent("OnChatMessageReceived", $"{target.name} is silenced this turn!");
        }
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        caster.TakeDamageDirect(1);
        Debug.Log($"{caster.name}'s Lightning was reflected back for 1 damage!");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Lightning was reflected, 1 damage returned!");
    }
}
