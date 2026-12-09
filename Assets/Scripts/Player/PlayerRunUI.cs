
using UnityEngine;
using TMPro;

public class PlayerRunUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerHealth;
    [SerializeField] private Player player;

    private void OnEnable()
    {
        if (player != null)
            player.OnHealthChanged += UpdateHealth;
    }

    private void Start()
    {
        if (player != null)
            UpdateHealth(player.CurrentHealth, player.MaxHealth);
    }

    private void OnDisable()
    {
        if (player != null)
            player.OnHealthChanged -= UpdateHealth;
    }

    private void UpdateHealth(float current, float max)
    {
        playerHealth.text = $"{current}/{max}";
    }
}
