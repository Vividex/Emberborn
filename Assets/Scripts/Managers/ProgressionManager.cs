using System;
using UnityEngine;

public sealed class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager Instance { get; private set; }

    [SerializeField] private FormDefinition[] formDefinitions;

    public Milestone CurrentMilestone { get; private set; } = Milestone.None;
    public FormDefinition CurrentForm { get; private set; }

    public event Action<FormDefinition> OnFormChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        CurrentForm = FormForMilestone(Milestone.None);
    }

    public void UnlockMilestone(Milestone milestone)
    {
        if (milestone <= CurrentMilestone)
        {
            return;
        }

        CurrentMilestone = milestone;
        FormDefinition newForm = FormForMilestone(CurrentMilestone);

        if (newForm != CurrentForm)
        {
            CurrentForm = newForm;
            OnFormChanged?.Invoke(CurrentForm);
        }
    }

    private FormDefinition FormForMilestone(Milestone milestone)
    {
        FormDefinition best = null;

        foreach (FormDefinition fd in formDefinitions)
        {
            if (fd.requiredMilestone <= milestone)
            {
                if (best == null || fd.requiredMilestone > best.requiredMilestone)
                {
                    best = fd;
                }
            }
        }

        return best;
    }
}
