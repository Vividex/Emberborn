using UnityEngine;
using UnityEngine.Events;

public sealed class Burnable : MonoBehaviour
{
    [SerializeField] private string barrierId;

    public UnityEvent OnBurnedEvent = new();

    private bool isBurned;

    private void Awake()
    {
        if (!string.IsNullOrEmpty(barrierId)
            && SaveManager.Instance != null
            && SaveManager.Instance.IsBarrierBurned(barrierId))
        {
            Destroy(gameObject);
        }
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
