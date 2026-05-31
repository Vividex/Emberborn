using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private float fadeDuration = 0.4f;
    [SerializeField] private CinemachineCamera virtualCamera;

    public string CurrentWorldScene { get; private set; }

    private Transform playerTransform;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (virtualCamera != null && playerTransform != null)
        {
            virtualCamera.Target = new CameraTarget
            {
                TrackingTarget = playerTransform,
                LookAtTarget   = playerTransform
            };
        }
    }

    private void Start()
    {
        StartCoroutine(LoadFromSave());
    }

    public void TransitionTo(string sceneName, string spawnPointId)
    {
        StartCoroutine(DoTransition(sceneName, spawnPointId, useSpawnPoint: true));
    }

    private IEnumerator LoadFromSave()
    {
        SaveData data = SaveManager.Instance.Data;
        yield return StartCoroutine(DoLoad(data.currentScene));

        if (playerTransform != null)
        {
            playerTransform.position = new Vector3(data.spawnX, data.spawnY, 0f);
        }

        yield return FadeIn();
    }

    private IEnumerator DoTransition(string sceneName, string spawnPointId, bool useSpawnPoint)
    {
        yield return FadeOut();
        yield return DoLoad(sceneName);

        if (useSpawnPoint)
        {
            SpawnPoint sp = FindSpawnPoint(spawnPointId);
            if (sp != null && playerTransform != null)
            {
                playerTransform.position = sp.transform.position;
            }
        }

        yield return FadeIn();
    }

    private IEnumerator DoLoad(string sceneName)
    {
        if (!string.IsNullOrEmpty(CurrentWorldScene))
        {
            yield return SceneManager.UnloadSceneAsync(CurrentWorldScene);
        }

        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        CurrentWorldScene = sceneName;
        UpdateCameraConfiner();
    }

    private void UpdateCameraConfiner()
    {
        if (virtualCamera == null)
        {
            return;
        }

        CameraConfiner confiner = Object.FindFirstObjectByType<CameraConfiner>();
        if (confiner == null)
        {
            return;
        }

        CinemachineConfiner2D c = virtualCamera.GetComponent<CinemachineConfiner2D>();
        if (c != null)
        {
            c.BoundingShape2D = confiner.BoundingShape;
        }
    }

    private SpawnPoint FindSpawnPoint(string id)
    {
        foreach (SpawnPoint sp in Object.FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
        {
            if (sp.spawnId == id)
            {
                return sp;
            }
        }

        return null;
    }

    private IEnumerator FadeOut()
    {
        return Fade(0f, 1f);
    }

    private IEnumerator FadeIn()
    {
        return Fade(1f, 0f);
    }

    private IEnumerator Fade(float from, float to)
    {
        float t = 0f;

        if (fadeCanvas == null)
        {
            yield break;
        }

        fadeCanvas.alpha = from;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        fadeCanvas.alpha = to;
    }
}
