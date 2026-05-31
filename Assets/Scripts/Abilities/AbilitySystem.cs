using System;
using UnityEngine;

[Flags]
public enum Ability
{
    None = 0,
    Ignite = 1,
    Burn = 2
}

public sealed class AbilitySystem : MonoBehaviour
{
    [SerializeField] private Ability unlockedAbilities = Ability.Ignite | Ability.Burn;

    public Ability UnlockedAbilities => unlockedAbilities;

    public bool IsUnlocked(Ability ability)
    {
        return (unlockedAbilities & ability) == ability;
    }

    public void SetUnlockedAbilities(Ability abilities)
    {
        unlockedAbilities = abilities;
    }
}
