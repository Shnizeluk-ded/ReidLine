using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private enum State 
    { 
        Idle, 
        Chase, 
        Attack, 
        Pain 
    }

    public static event Action<Vector3> PlayerShot;
    public static void NotifyPlayerShot(Vector3 pos) 
    {
        PlayerShot?.Invoke(pos);
    }

    [SerializeField] private Transform target;
    [SerializeField] private Player playerHealth;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Room room;

    private State state;
    private float stateTimer;
    private float repathTimer;
    private bool attackDone;
    private Color originalColor;
    private Coroutine flashCoroutine;

    [SerializeField] private EnemyConfig config;

    private EnemyData data;

    private void Awake()
    {
        data = new EnemyData();
        data.Initialize(config.maxHealth);

        agent.speed = config.chaseSpeed;
        agent.updateRotation = false;

        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        if (playerHealth == null && target != null)
            playerHealth = target.GetComponent<Player>();

        originalColor = spriteRenderer.color;
    }

    private void OnEnable()
    {
        PlayerShot += OnPlayerShot;
    } 
    private void OnDisable()
    {
        PlayerShot -= OnPlayerShot;
    }

    private void Start() 
    {
        ChangeState(State.Idle);
    } 

    private void Update()
    {
        if (data.IsDead) return;

        switch (state)
        {
            case State.Idle: UpdateIdle(); break;
            case State.Chase: UpdateChase(); break;
            case State.Attack: UpdateAttack(); break;
            case State.Pain: UpdatePain(); break;
        }
    }

    public void TakeDamage(float damage)
    {
        if (data.IsDead) return;

        data.TakeDamage(damage);
        PlayDamageFlash();

        if (data.IsDead)
        {
            Death();
            return;
        }

        if (UnityEngine.Random.value < config.painChance)
            ChangeState(State.Pain);
        else if (state == State.Idle)
            ChangeState(State.Chase);
    }

    public void SetRoom(Room room) => this.room = room;

    private void UpdateIdle()
    {
        if (TargetInRange(config.detectionRange))
            ChangeState(State.Chase);
    }

    private void UpdateChase()
    {
        if (target == null) { ChangeState(State.Idle); return; }
        if (TargetInRange(config.attackRange)) { ChangeState(State.Attack); return; }
        if (!agent.isOnNavMesh) return;

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            agent.SetDestination(target.position);
            repathTimer = config.repathInterval;
        }

        FaceDirection(agent.desiredVelocity);
    }

    private void UpdateAttack()
    {
        if (target == null) { ChangeState(State.Idle); return; }

        FaceDirection(DirectionToTarget());

        if (!TargetInRange(config.attackRange))
        {
            ChangeState(State.Chase);
            return;
        }

        stateTimer -= Time.deltaTime;

        if (!attackDone)
        {
            if (stateTimer <= 0f)
            {
                PerformAttack();
                attackDone = true;
                stateTimer = config.attackCooldown;
            }
        }
        else if (stateTimer <= 0f)
        {
            ChangeState(State.Chase);
        }
    }

    private void UpdatePain()
    {
        stateTimer -= Time.deltaTime;
        if (stateTimer <= 0f) ChangeState(State.Chase);
    }

    private void ChangeState(State newState)
    {
        state = newState;

        switch (newState)
        {
            case State.Idle: StopAgent(); 
                break;
            case State.Chase:
                ResumeAgent();
                repathTimer = 0f;
                break;
            case State.Attack:
                StopAgent();
                stateTimer = config.attackWindup;
                attackDone = false;
                break;
            case State.Pain:
                StopAgent();
                stateTimer = config.painDuration;
                break;
        }
    }

    private void PerformAttack()
    {
        if (playerHealth == null) return;
        if (!TargetInRange(config.attackRange)) return;
        playerHealth.TakeDamage(config.attackDamage);
    }

    private void OnPlayerShot(Vector3 shotPosition)
    {
        if (data.IsDead || state != State.Idle) return;
        if (Vector3.Distance(transform.position, shotPosition) <= config.hearingRange)
            ChangeState(State.Chase);
    }

    private void Death()
    {
        StopAgent();
        room?.EnemyDied();
        Destroy(gameObject);
    }

    private void StopAgent()
    {
        if (!agent.isOnNavMesh) return;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
    }

    private void ResumeAgent()
    {
        if (!agent.isOnNavMesh) return;
        agent.isStopped = false;
    }

    private bool TargetInRange(float range) =>
        target != null && Vector3.Distance(transform.position, target.position) <= range;

    private Vector3 DirectionToTarget()
    {
        if (target == null) return Vector3.zero;
        var d = target.position - transform.position;
        d.y = 0f;
        return d.sqrMagnitude < 0.001f ? Vector3.zero : d.normalized;
    }

    private void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        var look = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, config.turnSpeed * Time.deltaTime);
    }

    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(config.flashDuration);
        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    private void PlayDamageFlash()
    {
        if (spriteRenderer == null) return;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(DamageFlash());
    }

    public void SetTarget(Player player)
{
    if (player == null) return;

    playerHealth = player;
    target = player.transform;
}
}