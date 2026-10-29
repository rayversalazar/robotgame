using UnityEngine;

public class BodyPart : MonoBehaviour
{
    [Header("Identity")]
    public string partName = "Head";

    [Header("Health")]
    public int maxHealth = 6;
    public int currentHealth;

    /// <summary>
    /// Returns current health as a 0.0 to 1.0 percentage float.
    /// </summary>
    public float HealthNormalized => maxHealth > 0 ? (float)currentHealth / maxHealth : 1f;

    [Header("Repair")]
    public int scrapCostPerRepair = 2;
    public int healthRestoredPerRepair = 3;

    void Awake()
    {
        currentHealth = maxHealth;
        Debug.Log(partName + " ready: " + currentHealth + "/" + maxHealth);
    }

    public event System.Action<BodyPart> OnHealthChanged;
    public event System.Action<BodyPart> OnDestroyed;

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        Debug.Log(partName + " took " + amount + " damage: " + currentHealth + "/" + maxHealth);

        OnHealthChanged?.Invoke(this);

        if (currentHealth == 0)
        {
            OnDestroyed?.Invoke(this);
        }
    }

    public void Repair()
    {
        if (currentHealth >= maxHealth) return;

        currentHealth = Mathf.Clamp(currentHealth + healthRestoredPerRepair, 0, maxHealth);
        Debug.Log(partName + " repaired: " + currentHealth + "/" + maxHealth);

        OnHealthChanged?.Invoke(this);
    }

    [ContextMenu("Test Damage")]
    void TestDamage() { TakeDamage(2); }

    [ContextMenu("Test Repair")]
    void TestRepair() { Repair(); }

    public void FullRestore()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(this);
        Debug.Log(partName + " fully restored: " + currentHealth + "/" + maxHealth);
    }
}