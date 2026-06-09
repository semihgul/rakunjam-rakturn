using UnityEngine;

[CreateAssetMenu(fileName = "Orc_SpikedVest", menuName = "Cards/Orc/Spiked Vest")]
public class SO_OrcSpikedVest : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        caster.hasSpikedVest = true;
        Debug.Log($"{caster.name} equips Spiked Vest!");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name} put on a spiked vest!");
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        caster.hasSpikedVest = false;
        Debug.Log($"{caster.name}'s Spiked Vest was reflected. Cannot reflect damage this turn.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s spiked vest was reflected. Cannot reflect damage this turn.");
    }
}
