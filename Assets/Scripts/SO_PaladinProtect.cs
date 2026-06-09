using UnityEngine;

[CreateAssetMenu(fileName = "Paladin_Protect", menuName = "Cards/Paladin/Protect")]
public class SO_PaladinProtect : SO_Card
{
    public override void ApplyEffect(CharacterEntity caster, CharacterEntity target, TurnManager turnManager)
    {
        target.isProtectedByPaladin = true;
        target.paladinProtector = caster;
        Debug.Log($"{caster.name} is protecting {target.name}.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name} is protecting {target.name}.");
    }

    public override void ApplyReflectedEffect(CharacterEntity caster, CharacterEntity originalTarget, TurnManager turnManager)
    {
        originalTarget.isProtectedByPaladin = false;
        originalTarget.paladinProtector = null;
        Debug.Log($"{caster.name}'s Protect was reflected. Failed to protect {originalTarget.name}.");
        EvntManager.TriggerEvent("OnChatMessageReceived", $"{caster.name}'s Protect was reflected. {originalTarget.name} could not be protected.");
    }
}
