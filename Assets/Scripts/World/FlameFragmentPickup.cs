using UnityEngine;

public sealed class FlameFragmentPickup : MonoBehaviour
{
    [SerializeField] private string fragmentId;

    private void Awake()
    {
        if (SaveManager.Instance.IsFragmentCollected(fragmentId))
        {
            Destroy(gameObject);
            return;
        }

        if (TryGetComponent(out SpriteRenderer sr))
            sr.color = new Color(1f, 0.95f, 0.4f); // bright gold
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
