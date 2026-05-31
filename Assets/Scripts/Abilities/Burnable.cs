using UnityEngine;
using UnityEngine.Events;

public sealed class Burnable : MonoBehaviour
{
    [SerializeField] private string barrierId;

    public UnityEvent OnBurnedEvent = new();

    private bool isBurned;

    private void Awake()
    {
        if (TryGetComponent(out SpriteRenderer sr))
            sr.color = Color.red;

        if (!string.IsNullOrEmpty(barrierId)
            && SaveManager.Instance != null
            && SaveManager.Instance.IsBarrierBurned(barrierId))
        {
            Destroy(gameObject);
            return;
        }

        bool hasSolidCollider = false;
        foreach (var col in GetComponents<Collider2D>())
        {
            if (!col.isTrigger) { hasSolidCollider = true; break; }
        }
        if (!hasSolidCollider)
            Debug.LogWarning($"Burnable '{name}' has no solid Collider2D — player will pass through it.", this);
    }

    public void OnBurned()
    {
        if (isBurned)
        {
            return;
        }

        isBurned = true;
        Debug.Log($"{name} burned.", this);
        OnBurnedEvent.Invoke();

        if (!string.IsNullOrEmpty(barrierId) && SaveManager.Instance != null)
        {
            SaveManager.Instance.RecordBarrierBurned(barrierId);
        }

        Destroy(gameObject);
    }
}
