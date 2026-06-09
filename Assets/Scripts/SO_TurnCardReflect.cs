using UnityEngine;

[CreateAssetMenu(fileName = "TurnCard_Reflect", menuName = "Cards/Turn/Reflect")]
public class SO_TurnCardReflect : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        // Handled directly by TurnManager logic
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        // Handled directly by TurnManager logic
    }
}
