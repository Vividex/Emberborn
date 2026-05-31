using UnityEngine;

[CreateAssetMenu(fileName = "FormDefinition", menuName = "Emberborn/Form Definition")]
public sealed class FormDefinition : ScriptableObject
{
    public PlayerForm form;
    public Milestone requiredMilestone;
    public float maxHealth;
    public float moveSpeed;
    public float dashForce;
    public float jumpForce;
    public float abilityRange;
    public Ability unlockedAbilities;
}
