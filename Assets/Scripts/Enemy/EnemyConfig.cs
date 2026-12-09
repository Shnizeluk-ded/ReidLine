
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy/Enemy Config")]
public class EnemyConfig : ScriptableObject
{
    [Header("Health")]
    public float maxHealth;

    [Header("Pain")]
    [Range(0f, 1f)]
    public float painChance;
    public float painDuration;

    [Header("Movement")]
    public float chaseSpeed;
    public float turnSpeed;
    public float repathInterval;
    public float detectionRange;
    public float hearingRange;

    [Header("Attack")]
    public float attackRange;
    public float attackDamage;
    public float attackWindup;
    public float attackCooldown;

    [Header("Visual")]
    public float flashDuration;
}
