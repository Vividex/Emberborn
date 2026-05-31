using UnityEngine;

public sealed class FlameFragmentPickup : MonoBehaviour
{
    [SerializeField] private string fragmentId;

    private void Awake()
    {
        if (SaveManager.Instance.IsFragmentCollected(fragmentId))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        SaveManager.Instance.RecordFragmentCollected(fragmentId);
        Destroy(gameObject);
    }
}
