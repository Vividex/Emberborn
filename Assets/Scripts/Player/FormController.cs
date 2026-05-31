using UnityEngine;

[RequireComponent(typeof(PlayerController))]
[RequireComponent(typeof(HealthComponent))]
[RequireComponent(typeof(AbilitySystem))]
public sealed class FormController : MonoBehaviour
{
    private PlayerController playerController;
    private HealthComponent healthComponent;
    private AbilitySystem abilitySystem;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        healthComponent = GetComponent<HealthComponent>();
        abilitySystem = GetComponent<AbilitySystem>();
    }

    private void OnEnable()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnFormChanged += ApplyForm;
            ApplyForm(ProgressionManager.Instance.CurrentForm);
        }
    }

    private void OnDisable()
    {
        if (ProgressionManager.Instance != null)
        {
            ProgressionManager.Instance.OnFormChanged -= ApplyForm;
        }
    }

    private void ApplyForm(FormDefinition form)
    {
        if (form == null)
        {
            return;
        }

        playerController.ApplyFormStats(form.moveSpeed, form.dashForce, form.jumpForce);
        healthComponent.SetMaxHealth(form.maxHealth, fullHeal: true);
        abilitySystem.SetUnlockedAbilities(form.unlockedAbilities);
        GetComponent<IgniteAbility>()?.SetRange(form.abilityRange);
    }
}
