using UnityEngine;

[RequireComponent(typeof(AbilitySystem))]
public sealed class BurnAbility : MonoBehaviour
{
    private AbilitySystem abilitySystem;

    private void Awake()
    {
        abilitySystem = GetComponent<AbilitySystem>();
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!abilitySystem.IsUnlocked(Ability.Burn) || !other.CompareTag("Burnable"))
        {
            return;
        }

        if (other.TryGetComponent(out Burnable burnable))
        {
            burnable.OnBurned();
        }
    }
}
