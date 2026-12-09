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

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0f);

        if (currentHealth <= 0f)
            isDead = true;
    }

    public void Heal(float amount, float maxHealth)
    {
        if (isDead || amount <= 0f) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
    }

    public PlayerSaveData GetSaveData()
    {
        var saveData = new PlayerSaveData();
        saveData.currentHealth = currentHealth;
        saveData.isDead = isDead;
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
}
