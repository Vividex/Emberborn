using UnityEngine;
using UnityEngine.Events;

public sealed class Igniteable : MonoBehaviour
{
    public UnityEvent OnIgnitedEvent = new();

    public void OnIgnited()
    {
        Debug.Log($"{name} ignited.", this);
        OnIgnitedEvent.Invoke();
    }
}
