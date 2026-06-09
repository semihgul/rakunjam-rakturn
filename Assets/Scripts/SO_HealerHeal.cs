using UnityEngine;

[CreateAssetMenu(fileName = "Healer_Heal", menuName = "Cards/Healer/Heal")]
public class SO_HealerHeal : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        target.Heal(2);
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        caster.TakeDamageDirect(2);
        Debug.Log($"{caster.name}'s Heal was reflected, dealing 2 damage to self!");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Heal was reflected, took 2 self-damage!");
    }
}
