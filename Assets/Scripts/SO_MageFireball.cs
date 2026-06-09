using UnityEngine;

[CreateAssetMenu(fileName = "Mage_Fireball", menuName = "Cards/Mage/Fireball")]
public class SO_MageFireball : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        target.TakeDamage(1, caster);
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        // Taking 3 damage directly
        caster.TakeDamageDirect(3);
        Debug.Log($"{caster.name}'s Fireball was reflected back for 3 damage!");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Fireball was reflected, 3 damage returned!");
    }
}
