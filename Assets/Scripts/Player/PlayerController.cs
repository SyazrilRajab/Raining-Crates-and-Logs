using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Handles player movement, input, health, dash mechanics,
/// temporary effects, and player state transitions.
/// </summary>
public class PlayerController : MonoBehaviour, IDamageable
{
    // ========================
    // Inspector Settings
    // ========================
    [SerializeField] private int maxHP = 3;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float stickySlowMultiplier = 0.5f;
    [SerializeField] private float slideSpeed = 12f;

    // ========================
    // Public Properties
    // ========================
    private float XRangeMin => CameraManager.Instance.LeftBoundary;
    private float XRangeMax => CameraManager.Instance.RightBoundary;
    public float LastInput => lastInput;
    public float MoveInput => moveInput;
    public float Speed => speed;
    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;
    public bool DashPressed => dashPressed;
    public bool IsDashing => currentState is PlayerDashState;
    public bool CanDash => !dashOnCooldown;

    // ========================
    // Components
    // ========================

    private Camera mainCamera;
    private Renderer playerRenderer;
    private TrailRenderer trail;
    private Animator animator;

    // ========================
    // Input
    // ========================

    // Mobile drag movement
    private bool isDragging;
    private Vector2 dragCurrent;
    private float dragInput;
    private float moveInput;
    // Stores last movement direction for dash behavior
    private float lastInput;
    private bool dashPressed;
    private bool dashOnCooldown;

    // ========================
    // Health & Status
    // ========================

    private int baseMaxHP;
    private float baseDashCooldown;
    private float baseMoveSpeed;
    private int currentHP;
    private float baseSpeed;
    private float defaultDashCooldown;
    private int defaultMaxHP;
    // Temporary defensive pickup
    private bool hasShield;
    private bool isSliding;
    private float slideDirection;
    private readonly List<StickyObstacle> stickyObstacles = new();

    // ========================
    // State Machine
    // ========================

    private IPlayerState currentState;
    
    // ========================
    // Position Locking
    // ========================

    // Keeps player constrained to gameplay lane
    private float lockedY;
    private float lockedZ;

    private Vector3 startPosition;

    void Start()
    {
        baseMoveSpeed = speed;
        baseDashCooldown = dashCooldown;
        baseMaxHP = maxHP;
        baseSpeed = speed;
        defaultDashCooldown = dashCooldown;
        defaultMaxHP = maxHP;
        mainCamera = Camera.main;
        startPosition = transform.position;
        currentHP = maxHP;
        shieldVisual.SetActive(false);

        // Lock player to gameplay plane
        lockedY = transform.position.y;
        lockedZ = transform.position.z;
        GameEvents.OnHealthChanged?.Invoke(currentHP);
        // Player begins inactive until gameplay starts
        SetState(new PlayerStoppedState(this));
        playerRenderer = GetComponentInChildren<Renderer>();
        trail = GetComponent<TrailRenderer>();
        animator = GetComponentInChildren<Animator>();
    }
    void Update()
    {
        float input = moveInput;

        // Override keyboard/controller input while dragging
        if (isDragging)
        {
            float playerScreenX = mainCamera.WorldToScreenPoint(transform.position).x;
            float deltaX = dragCurrent.x - playerScreenX;
            // Prevent tiny drag movements from moving player
            float deadZone = 20f;
            if (Mathf.Abs(deltaX) < deadZone)
            {
                dragInput = 0f;
            }
            else
            {
                dragInput = Mathf.Clamp(deltaX / 200f, -1f, 1f);
            }
            input = dragInput;
        }
        else
        {
            dragInput = 0f;
        }

        if (Mathf.Abs(input) > 0.01f)
        {
            // Remember last movement direction for dash
            lastInput = input;
        }
        currentState?.Move(input);
        currentState?.Update();
        animator.SetFloat("Speed_f",Mathf.Abs(input));
    }
    void LateUpdate()
    {
        ClampToArena();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }
    public void Move(float input)
    {
        if (isSliding)
        {
            transform.Translate(Vector3.right * slideDirection * slideSpeed * Time.deltaTime);

            ClampToArena();

            if (transform.position.x <= XRangeMin || transform.position.x >= XRangeMax)
            {
                isSliding = false;
            }

            return;
        }
        transform.Translate(Vector3.right * input * speed * Time.deltaTime);

        ClampToArena();
    }

    // Damage is processed through player states
    // so invulnerability states can intercept hits
    public void TakeDamage()
    {
        currentState?.TakeDamage();
    }

    public void SetState(IPlayerState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    // ========================
    // Event Subscriptions
    // ========================
    void OnEnable()
    {
        GameEvents.OnGameStart += EnablePlayer;
        GameEvents.OnRestart += ResetPlayer;
        GameEvents.OnResumed += ResumePlayer;
        GameEvents.OnGameOver += StopPlayer;
        GameEvents.OnPaused += StopPlayer;
    }

    void OnDisable()
    {
        GameEvents.OnGameStart -= EnablePlayer;
        GameEvents.OnRestart -= ResetPlayer;
        GameEvents.OnResumed -= ResumePlayer;
        GameEvents.OnGameOver -= StopPlayer;
        GameEvents.OnPaused -= StopPlayer;
    }

    void EnablePlayer()
    {
        SetState(new PlayerActiveState(this));
    }
    private void StopPlayer()
    {
        SetState(new PlayerStoppedState(this));
    }

    void ResumePlayer()
    {
        SetState(new PlayerActiveState(this));
    }

    void ResetPlayer()
    {
        dashPressed = false;
        transform.position = startPosition;
        maxHP = baseMaxHP;
        speed = baseMoveSpeed;
        baseSpeed = baseMoveSpeed;
        dashCooldown = baseDashCooldown;
        currentHP = maxHP;
        ResetUpgrades();
        GameEvents.OnHealthChanged?.Invoke(currentHP);
        dashOnCooldown = false;
        SetState(new PlayerStoppedState(this));
    }
    // ========================
    // Health
    // ========================
    public void ApplyDamage(int amount)
    {
        // Shield absorbs one incoming hit
        if (ConsumeShield())
        {
            return;
        }
        currentHP -= amount;

        if (currentHP < 0)
            currentHP = 0;

        GameEvents.OnHealthChanged?.Invoke(currentHP);

        if (currentHP <= 0)
        {
            GameEvents.OnPlayerDied?.Invoke();
        }
    }
    public void Heal(int amount)
    {
        currentHP += amount;
        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }
        GameEvents.OnHealthChanged?.Invoke(currentHP);
    }
    // Enables one-time damage protection
    public void EnableShield()
    {
        hasShield = true;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(true);
        }
    }

    // Returns true if shield absorbed the hit
    public bool ConsumeShield()
    {
        if (!hasShield)
            return false;

        hasShield = false;

        if (shieldVisual != null)
        {
            shieldVisual.SetActive(false);
        }

        return true;
    }
    // ========================
    // Upgrades
    // ========================
    private void ResetUpgrades()
    {
        speed = baseSpeed;
        dashCooldown = defaultDashCooldown;
        maxHP = defaultMaxHP;

        stickyObstacles.Clear();

        UpdateStickySpeed();

        hasShield = false;

        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }
    public void ApplyUpgrade(UpgradeData upgrade)
    {
        switch (upgrade.type)
        {
            case UpgradeType.MaxHealth:
                maxHP += Mathf.RoundToInt(upgrade.amount);
                Heal(Mathf.RoundToInt(upgrade.amount));
                break;

            case UpgradeType.Shield:
                EnableShield();
                break;

            case UpgradeType.DashCooldown:
                dashCooldown = Mathf.Max(0.2f, dashCooldown - upgrade.amount);
                break;

            case UpgradeType.DashSpeed:
                // We'll implement this later.
                break;

            case UpgradeType.MoveSpeed:
                speed += upgrade.amount;
                break;

            case UpgradeType.ScoreMultiplier:
                // We'll implement this later.
                break;
        }
    }
    // ========================
    // Dash
    // ========================
    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            dashPressed = true;
        }
    }
    private IEnumerator DashCooldownRoutine()
    {
        dashOnCooldown = true;
        yield return new WaitForSeconds(dashCooldown);
        dashOnCooldown = false;
        GameEvents.OnDashReady?.Invoke();
    }
    public void ConsumeDash()
    {
        dashPressed = false;
        NotifyStickiesDash();
        GameEvents.OnDashUsed?.Invoke(dashCooldown);
        StartCoroutine(DashCooldownRoutine());
    }
    public void DashMove(float dashSpeed)
    {
        transform.Translate(Vector3.right * LastInput * dashSpeed * Time.deltaTime);
    }
    public void ClampToArena()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, XRangeMin, XRangeMax);
        pos.y = lockedY;
        pos.z = lockedZ;

        transform.position = pos;
    }
    
    public void OnPointPress(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            isDragging = true;
        }

        if (context.canceled)
        {
            isDragging = false;

            // dash on release
            currentState?.Dash();
        }
    }
    public void OnPointerPos(InputAction.CallbackContext context)
    {
        dragCurrent = context.ReadValue<Vector2>();
    }

    // ========================
    // Visual Effects
    // ========================
    public Coroutine FlashCoroutine 
    { 
        get; 
        private set; 
    }
    public void StartDamageFlash()
    {
        // Prevent overlapping flash coroutines
        if (FlashCoroutine != null)
        {
            StopCoroutine(FlashCoroutine);
        }

        FlashCoroutine = StartCoroutine(DamageFlashRoutine());
    }
    private IEnumerator DamageFlashRoutine()
    {
        float flashDuration = 2f;
        float flashInterval = 0.1f;

        float timer = 0f;

        while (timer < flashDuration)
        {
            playerRenderer.enabled = !playerRenderer.enabled;

            yield return new WaitForSeconds(flashInterval);

            timer += flashInterval;
        }

        playerRenderer.enabled = true;

        FlashCoroutine = null;
    }
    public void EnableDashTrail()
    {
        if (trail != null)
        {
            trail.emitting = true;
        }
    }

    public void DisableDashTrail()
    {
        if (trail != null)
        {
            trail.emitting = false;
        }
    }
    // ========================
    // Sticky Effects
    // ========================
    public void AttachSticky(StickyObstacle sticky)
    {
        stickyObstacles.Add(sticky);
        UpdateStickySpeed();
    }
    public void RemoveSticky(StickyObstacle sticky)
    {
        if (!stickyObstacles.Remove(sticky))
            return;

        UpdateStickySpeed();
        Destroy(sticky.gameObject);
    }
    private void UpdateStickySpeed()
    {
        speed = baseSpeed * Mathf.Pow(stickySlowMultiplier, stickyObstacles.Count);
    }
    private void NotifyStickiesDash()
    {
        foreach (StickyObstacle sticky in new List<StickyObstacle>(stickyObstacles))
        {
            sticky.OnDash();
        }
    }
    // ========================
    // Slide Effects
    // ========================
    public void StartSliding(float direction)
    {
        if (isSliding)
            return;

        isSliding = true;
        slideDirection = direction;
    }
}