using UnityEngine;

public sealed class SceneTransitionTrigger : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private string targetSpawnPointId;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneLoader.Instance.TransitionTo(targetScene, targetSpawnPointId);
        }
    }
}
