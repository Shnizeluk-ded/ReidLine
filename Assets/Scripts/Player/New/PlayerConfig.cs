using UnityEngine;

[CreateAssetMenu(menuName = "Player/Player Config")]
public class PlayerConfig : ScriptableObject
{
    [Header("Movement")]
    public float maxSpeed;
    public float accelTime;
    public float decelTime;
    public float turnSpeed;
    public float gravity;

    [Header("Health")]
    public float maxHealth;

    [Header("Gun")]
    public float damage;
    public float fireHoldTime;
    public float shootCooldown;
    public float shootSpriteTime;

    [Header("Interaction")]
    public float interactDistance;
}