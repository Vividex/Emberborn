using UnityEngine;
using UnityEngine.Events;

public sealed class Igniteable : MonoBehaviour
{
    public UnityEvent OnIgnitedEvent = new();

    private void Awake()
    {
        if (TryGetComponent(out SpriteRenderer sr))
            sr.color = new Color(1f, 0.5f, 0f); // orange
    }

    public void OnIgnited()
    {
        Debug.Log($"{name} ignited.", this);
        OnIgnitedEvent.Invoke();
    }
}
