using TMPro;
using UnityEngine;

public sealed class DebugHUD : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI formLabel;
    [SerializeField] private TextMeshProUGUI healthLabel;
    [SerializeField] private TextMeshProUGUI abilitiesLabel;

    private HealthComponent playerHealth;
    private AbilitySystem abilitySystem;

    private void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;
        playerHealth = player.GetComponent<HealthComponent>();
        abilitySystem = player.GetComponent<AbilitySystem>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            SaveManager.Instance.ClearSave();
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
            Debug.Log("Save cleared — reloading from Room 1.");
        }

        if (ProgressionManager.Instance != null && formLabel != null)
            formLabel.text = $"Form: {ProgressionManager.Instance.CurrentForm?.form}";

        if (playerHealth != null && healthLabel != null)
            healthLabel.text = $"HP: {playerHealth.CurrentHealth:0}/{playerHealth.MaxHealth:0}";

        if (abilitySystem != null && abilitiesLabel != null)
            abilitiesLabel.text = $"Abilities: {abilitySystem.UnlockedAbilities} | F9: clear save & restart";
    }
}
