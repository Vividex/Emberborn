using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AbilitySystem))]
public sealed class IgniteAbility : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private LayerMask interactableLayer = 1 << 11;
    [SerializeField] private float interactionRadius = 1f;

    private AbilitySystem abilitySystem;
    private InputAction interactAction;

    private void Awake()
    {
        abilitySystem = GetComponent<AbilitySystem>();

        if (inputActions == null)
        {
            Debug.LogError($"{nameof(IgniteAbility)} requires an InputActionAsset.", this);
            enabled = false;
            return;
        }

        interactAction = inputActions.FindAction("Interact", true);
    }

    private void OnEnable()
    {
        interactAction?.Enable();
    }

    private void OnDisable()
    {
        interactAction?.Disable();
    }

    private void Update()
    {
        if (interactAction.WasPressedThisFrame())
        {
            TryIgniteNearbyObjects();
        }
    }

    private void TryIgniteNearbyObjects()
    {
        if (!abilitySystem.IsUnlocked(Ability.Ignite))
        {
            return;
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableLayer);

        foreach (Collider2D hit in hits)
        {
            if (!hit.CompareTag("Igniteable"))
            {
                continue;
            }

            if (hit.TryGetComponent(out Igniteable igniteable))
            {
                igniteable.OnIgnited();
            }
        }
    }

    public void SetRange(float range)
    {
        interactionRadius = range;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}
