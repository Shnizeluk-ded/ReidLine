using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class Player : MonoBehaviour
{
    [SerializeField] private string playerId;
    public string PlayerId => playerId;

    [SerializeField] private PlayerConfig config;

    private PlayerData data;
    private SaveSystem saveSystem;

    public float CurrentHealth => data.CurrentHealth;
    public float MaxHealth => config.maxHealth;

    public event Action<float, float> OnHealthChanged;

    [Header("Moovement")]
    [SerializeField] private CharacterController cc;

    private Vector3 velocity;
    private Vector3 moveDir;
    private float t;
    private float vy;

    public float HorizontalSpeed => new Vector3(velocity.x, 0f, velocity.z).magnitude;

    public bool IsGrounded => cc.isGrounded;

    private bool inputEnabled = true;

    [Header("Gun")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite shootSprite;
    [SerializeField] private Sprite defaultSprite;

    private Coroutine shootCoroutine;

    [Header("Interaction")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private InventoryWindowController windowController;

    [SerializeField] private Inventory inventory;
    [SerializeField] private ItemDatabase database;

    private void Awake()
    {
        saveSystem = new SaveSystem();
        data = new PlayerData();
        data.Initialize(config.maxHealth);

        if (RunManager.Instance.IsNewRun())
            return;

        GameSaveData saveData = saveSystem.LoadGame();
        PlayerSaveData playerSave = saveData?.GetPlayer(playerId);

        if (playerSave == null)
            return;

        data.LoadFromSave(playerSave, MaxHealth);
        inventory.LoadFromSave(playerSave.inventory, database);
    }

    private void Update()
    {
        if(Keyboard.current.lKey.wasPressedThisFrame)
            Debug.Log(CurrentHealth);

        var kb = Keyboard.current;
        var mouse = Mouse.current;

        if (mouse.leftButton.wasPressedThisFrame && !windowController.IsInventoryOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (kb == null || mouse == null) return;

        if (!inputEnabled)
        {
            t = 0f;
            velocity = Vector3.zero;

            vy = cc.isGrounded ? -2f : vy + config.gravity * Time.deltaTime;
            cc.Move(Vector3.up * vy * Time.deltaTime);

            return;
        }

        transform.Rotate(0f, mouse.delta.ReadValue().x * config.turnSpeed, 0f);

        float x = (kb.dKey.isPressed ? 1f : 0f) -
                  (kb.aKey.isPressed ? 1f : 0f);

        float z = (kb.wKey.isPressed ? 1f : 0f) -
                  (kb.sKey.isPressed ? 1f : 0f);

        Vector3 input = Vector3.ClampMagnitude(
            transform.right * x + transform.forward * z, 1f);

        if (input.sqrMagnitude > 0.0001f)
        {
            moveDir = input.normalized;
            t = Mathf.MoveTowards(t, 1f, Time.deltaTime / config.accelTime);
        }
        else
        {
            t = Mathf.MoveTowards(t, 0f, Time.deltaTime / config.decelTime);
        }

        velocity = moveDir * (config.maxSpeed * t * t);

        vy = cc.isGrounded ? -2f : vy + config.gravity * Time.deltaTime;

        cc.Move((velocity + Vector3.up * vy) * Time.deltaTime);

        if (mouse.leftButton.isPressed && Time.time >= data.LastShotTime + config.shootCooldown)
        {
            Shoot();
        }
    }

    public void TakeDamage(float damage)
    {
        bool damageResult = data.TakeDamage(damage);

        if (!damageResult)
            return;

        if (data.IsDead)
        {
            Die();
            return;
        }
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void Heal(float amount)
    {
        bool healResult = data.Heal(amount, config.maxHealth);

        if (!healResult)
            return;

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Die()
    {
        RunManager.Instance.EndRun(this);
    }

    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
    }

    private void Shoot()
    {
        data.SetLastShotTime(Time.time);

        if (shootCoroutine != null)
            StopCoroutine(shootCoroutine);

        shootCoroutine = StartCoroutine(ShowShootSprite());

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit))
        {
            if (hit.collider.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage(config.damage, transform);
            }
        }
    }

    private IEnumerator ShowShootSprite()
    {
        spriteRenderer.sprite = shootSprite;

        yield return new WaitForSeconds(config.shootSpriteTime);

        spriteRenderer.sprite = defaultSprite;
        shootCoroutine = null;
    }

    public bool IsFiring()
    {
        return Time.time < data.LastShotTime + config.fireHoldTime;
    }

    private void OnEnable()
    {
        interactAction.action.performed += OnInteract;
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.performed -= OnInteract;
        interactAction.action.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (windowController.IsInventoryOpen)
        {
            windowController.ClosePlayerInventory();
            return;
        }
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out RaycastHit hit, config.interactDistance))
        {
            LootContainer container =
                hit.collider.GetComponentInParent<LootContainer>();

            if (container != null)
            {
                windowController.OpenContainer(container.GetInventory());
            }
        }
    }
    public PlayerSaveData GetSaveData()
    {
        PlayerSaveData saveData = data.GetSaveData();
        saveData.playerId = playerId;
        saveData.inventory = inventory.GetSaveData();

        return saveData;
    }

    public void LoadFromSave(PlayerSaveData saveData)
    {
        if (saveData == null) return;

        data.LoadFromSave(saveData, MaxHealth);
        inventory.LoadFromSave(saveData.inventory, database);

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}
