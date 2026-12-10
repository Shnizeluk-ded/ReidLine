using UnityEngine;

public class PlayerData
{
    private float currentHealth;
    private bool isDead;
    private float lastShotTime;

    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;
    public float LastShotTime => lastShotTime;

    public void SetLastShotTime(float time)
    {
        lastShotTime = time;
    }

    public void Initialize(float maxHealth)
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public bool TakeDamage(float damage)
    {
        if (isDead || damage <= 0f) return false;

        float previousHealth = currentHealth;
        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        if (currentHealth <= 0f)
        {
            isDead = true;
        }
        if (currentHealth != previousHealth)
            return true;
        return false;
    }

    public bool Heal(float amount, float maxHealth)
    {
        if (isDead || amount <= 0f) return false;

        var previousHealth = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        if (currentHealth != previousHealth)
            return true;
        return false;
    }

    public PlayerSaveData GetSaveData()
    {
        var saveData = new PlayerSaveData();
        saveData.currentHealth = currentHealth;
        return saveData;
    }

    public void LoadFromSave(PlayerSaveData saveData, float maxHealth)
    {
        if(saveData.currentHealth < 0)
            currentHealth = 0;
        else if(saveData.currentHealth > maxHealth)
            currentHealth = maxHealth;
        else
            currentHealth = saveData.currentHealth;

        isDead = currentHealth <= 0f;
    }

    public void ResetHealth(float maxHealth)
    {
        currentHealth = maxHealth;
        isDead = false;
    }
}
