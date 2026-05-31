using UnityEngine;

public sealed class ProgressionTestTrigger : MonoBehaviour
{
    [SerializeField] private Milestone milestone = Milestone.AshenForestComplete;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ProgressionManager.Instance?.UnlockMilestone(milestone);
        }
    }
}
