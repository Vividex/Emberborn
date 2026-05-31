using UnityEngine;

public sealed class CheckpointTrigger : MonoBehaviour
{
    [SerializeField] private SpriteRenderer indicator;

    private bool activated;

    private void Awake()
    {
        if (TryGetComponent(out SpriteRenderer sr))
            sr.color = new Color(0.8f, 0.8f, 0f); // dim yellow — brightens on activation
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !other.CompareTag("Player"))
        {
            return;
        }

        activated = true;
        SaveManager.Instance.RecordCheckpoint(
            SceneLoader.Instance.CurrentWorldScene,
            other.transform.position.x,
            other.transform.position.y
        );

        if (indicator != null)
        {
            indicator.color = Color.yellow;
        }
    }
}
