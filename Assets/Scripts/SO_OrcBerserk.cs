using UnityEngine;

[CreateAssetMenu(fileName = "Orc_Berserk", menuName = "Cards/Orc/Berserk")]
public class SO_OrcBerserk : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        int halfHealth = caster.maxHealth / 2;
        caster.ModifyMaxHealth(-halfHealth);
        caster.permanentDamageReduction += 1;
        Debug.Log($"{caster.name} goes Berserk! Max health halved, permanent damage reduction +1.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name} went berserk! Max HP halved, permanent damage reduction +1.");
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        caster.ModifyMaxHealth(caster.maxHealth); // Doubles max health
        caster.damageTakenMultiplier = 2;
        Debug.Log($"{caster.name}'s Berserk was reflected! Max health doubled, takes double damage.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Berserk was reflected! Max HP doubled, takes double damage.");
    }
}
