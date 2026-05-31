using UnityEngine;
using UnityEngine.Events;

public sealed class HealthComponent : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;

    public UnityEvent OnDamaged = new();
    public UnityEvent OnDeath = new();

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead { get; private set; }

    private void Awake()
    {
        currentHealth = currentHealth <= 0f ? maxHealth : Mathf.Min(currentHealth, maxHealth);
        IsDead = currentHealth <= 0f;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        OnDamaged.Invoke();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f)
        {
            return;
        }

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public void SetMaxHealth(float newMax, bool fullHeal = false)
    {
        if (newMax <= 0f)
        {
            return;
        }

        float ratio = fullHeal ? 1f : currentHealth / maxHealth;
        maxHealth = newMax;
        currentHealth = Mathf.Clamp(maxHealth * ratio, 0f, maxHealth);
    }

    public void Die()
    {
        if (IsDead)
        {
            return;
        }

        IsDead = true;
        currentHealth = 0f;
        OnDeath.Invoke();
    }
}
