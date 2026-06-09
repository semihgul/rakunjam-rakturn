using UnityEngine;

[CreateAssetMenu(fileName = "BasicAttack", menuName = "Cards/Basic Attack")]
public class SO_AttackCard : SO_Card
{
    public int damage = 1;

    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        target.TakeDamage(damage, caster);
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        caster.TakeDamage(damage, originalTarget);
    }
}
