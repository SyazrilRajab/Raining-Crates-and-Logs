using System.Collections;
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

    // Current arena bounds
    // May later become dynamic with procedural levels
    [SerializeField] private float xRangeMax = 20f;
    [SerializeField] private float xRangeMin = 0f;

    // ========================
    // Public Properties
    // ========================

    public float LastInput => lastInput;
    public float MoveInput => moveInput;
    public float Speed => speed;
    public int CurrentHP => currentHP;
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

    private int currentHP;
 
    // Temporary defensive pickup
    private bool hasShield;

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
            float playerScreenX =
            mainCamera.WorldToScreenPoint(transform.position).x;

            float deltaX =
                dragCurrent.x - playerScreenX;

            // Prevent tiny drag movements from moving player
            float deadZone = 20f;

            
            if (Mathf.Abs(deltaX) < deadZone)
            {
                dragInput = 0f;
            }
            else
            {
                dragInput =
                    Mathf.Clamp(deltaX / 200f, -1f, 1f);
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

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }

    public void Move(float input)
    {
        transform.Translate(Vector3.right * input * speed * Time.deltaTime);

        ClampHorizontalPosition();
    }
    private void ClampHorizontalPosition()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x,xRangeMin,xRangeMax);

        transform.position = pos;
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
        GameEvents.OnGameOver += DisablePlayer;
        GameEvents.OnRestart += ResetPlayer;
        GameEvents.OnPaused += PausePlayer;
        GameEvents.OnResumed += ResumePlayer;
    }

    void OnDisable()
    {
        GameEvents.OnGameStart -= EnablePlayer;
        GameEvents.OnGameOver -= DisablePlayer;
        GameEvents.OnRestart -= ResetPlayer;
        GameEvents.OnPaused -= PausePlayer;
        GameEvents.OnResumed -= ResumePlayer;
    }

    void EnablePlayer()
    {
        SetState(new PlayerActiveState(this));
    }

    void DisablePlayer()
    {
        SetState(new PlayerStoppedState(this));
    }

    void PausePlayer()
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

        currentHP = maxHP;
        GameEvents.OnHealthChanged?.Invoke(currentHP);

        dashOnCooldown = false;

        SetState(new PlayerStoppedState(this));
    }
    public void ApplyDamage(int amount)
    {
        // Shield absorbs one incoming hit
        if (ConsumeShield())
        {
            Debug.Log("Shield blocked damage");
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
    public void OnDash(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Debug.Log("Dash pressed");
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
        GameEvents.OnDashUsed?.Invoke(dashCooldown);
        StartCoroutine(DashCooldownRoutine());
    }
    public void DashMove(float dashSpeed)
    {
        transform.Translate(
            Vector3.right * LastInput * dashSpeed * Time.deltaTime
        );
    }
    public void ClampToArena()
    {
        Vector3 pos = transform.position;

        pos.y = lockedY;
        pos.z = lockedZ;

        pos.x = Mathf.Clamp(pos.x, xRangeMin, xRangeMax);

        transform.position = pos;
    }
    void LateUpdate()
    {
        ClampToArena();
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
}