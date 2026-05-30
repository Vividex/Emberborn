using UnityEngine;
using UnityEngine.Events;

public sealed class Burnable : MonoBehaviour
{
    public UnityEvent OnBurnedEvent = new();

    private bool isBurned;

    public void OnBurned()
    {
        if (isBurned)
        {
            return;
        }

        isBurned = true;
        Debug.Log($"{name} burned.", this);
        OnBurnedEvent.Invoke();
        Destroy(gameObject);
    }
}
