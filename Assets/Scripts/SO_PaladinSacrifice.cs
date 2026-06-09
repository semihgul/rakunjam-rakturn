using UnityEngine;

[CreateAssetMenu(fileName = "Paladin_Sacrifice", menuName = "Cards/Paladin/Sacrifice")]
public class SO_PaladinSacrifice : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        caster.TakeDamageDirect(1);
        target.Heal(2);
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        originalTarget.TakeDamageDirect(1);
        caster.Heal(2);
        Debug.Log($"{caster.name}'s Sacrifice was reflected! Roles reversed.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Sacrifice was reflected! Roles swapped.");
    }
}
