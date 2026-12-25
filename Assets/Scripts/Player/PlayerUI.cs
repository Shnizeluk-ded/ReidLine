using UnityEngine;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private TextMeshProUGUI healthText;

    private void Start()
    {
        UpdateHealth(player.CurrentHealth, player.MaxHealth);
    }
    private void OnEnable()
    {
        player.OnHealthChanged += UpdateHealth;
        
    }

    private void OnDisable()
    {
        player.OnHealthChanged -= UpdateHealth;
    }

    private void UpdateHealth(float currentHealth, float maxHealth)
    {
        healthText.text = $"{currentHealth:0} / {maxHealth:0}";
    }
}
