using UnityEngine;
using System.Collections.Generic;

public class ActionCommand
{
    public CharacterEntity caster;
    public SO_Card card;
    public List<CharacterEntity> targets;

    public ActionCommand(CharacterEntity caster, SO_Card card, List<CharacterEntity> targets)
    {
        this.caster = caster;
        this.card = card;
        this.targets = targets;
    }
}
