using UnityEngine;

public enum CardType
{
    Attack,
    Race1,
    Race2,
    Reflect,
    Randomize
}

public enum CardTargetType
{
    SingleEnemy,
    AllEnemies,
    Self,
    SingleAllyOrSelf, // For Paladin/Healer targeting
    Any
}
