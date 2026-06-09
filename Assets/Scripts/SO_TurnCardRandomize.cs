using UnityEngine;

[CreateAssetMenu(fileName = "TurnCard_Randomize", menuName = "Cards/Turn/Randomize")]
public class SO_TurnCardRandomize : SO_Card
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
