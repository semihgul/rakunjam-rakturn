using UnityEngine;

[CreateAssetMenu(fileName = "Healer_Drain", menuName = "Cards/Healer/Drain")]
public class SO_HealerDrain : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        target.TakeDamageDirect(1);
        caster.Heal(1);
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        caster.TakeDamageDirect(1);
        originalTarget.Heal(1);
        Debug.Log($"{caster.name}'s Drain was reflected!");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Drain was reflected!");
    }
}
