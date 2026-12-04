using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// PARTE 1 - Movimiento del personaje con el Input System.
/// Usa la acción "Player/Move" del archivo InputSystem_Actions que ya existe en el proyecto.
/// El personaje se mueve con un Rigidbody (física) y gira hacia donde camina.
///
/// MEJORAS:
///  - SPRINT con Shift (acción "Player/Sprint"), que gasta ENERGÍA. La energía se recarga sola.
///    Si la gastas toda quedas "agotado" hasta recuperar el 25%.
///  - SUPER VELOCIDAD temporal (power-up del rayo): ApplySpeedBoost().
///  - EMPUJÓN (knockback) al recibir un golpe: ApplyKnockback() quita el control un instante.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Input (arrastra aquí la acción Player/Move)")]
    [SerializeField] private InputActionReference moveAction;

    [Header("Movimiento")]
    [SerializeField] private float speed = 5f;           // metros por segundo
    [SerializeField] private float rotationSpeed = 10f;  // qué tan rápido gira hacia la dirección de movimiento

    [Header("Cámara (opcional: si está vacío usa la Main Camera)")]
    [SerializeField] private Transform cameraTransform;

    [Header("MEJORA: Sprint y energía (acción Player/Sprint = Shift)")]
    [SerializeField] private InputActionReference sprintAction; // si está vacío se usa Shift izquierdo
    [SerializeField] private float sprintMultiplier = 1.6f;
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float energyDrain = 35f;   // energía por segundo al correr
    [SerializeField] private float energyRegen = 22f;   // energía por segundo al descansar
    [SerializeField] private float regenDelay = 0.8f;   // espera antes de empezar a recargar

    private Rigidbody rb;
    private Vector2 moveInput;   // lo que leemos del teclado / mando (x = izquierda/derecha, y = adelante/atrás)

    private float energy;
    private float regenTimer;
    private bool isSprinting;
    private bool exhausted;

    private float boostTimer;
    private float boostMultiplier = 1f;
    private float controlLockTimer; // mientras sea > 0 el jugador no controla (empujón)

    // Para el HUD
    public float Energy => energy;
    public float MaxEnergy => maxEnergy;
    public bool IsSprinting => isSprinting;
    public bool IsExhausted => exhausted;
    public float BoostTimeLeft => boostTimer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // evita que la física tumbe al personaje
        energy = maxEnergy;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void OnEnable()
    {
        // Las acciones deben estar activadas para poder leerlas
        if (moveAction != null) moveAction.action.Enable();
        if (sprintAction != null) sprintAction.action.Enable();
    }

    private void Update()
    {
        // 1) LEER el input en Update (cada frame)
        moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        UpdateEnergy();

        if (boostTimer > 0f) boostTimer -= Time.deltaTime;
        if (controlLockTimer > 0f) controlLockTimer -= Time.deltaTime;
    }

    private void UpdateEnergy()
    {
        bool sprintHeld = sprintAction != null
            ? sprintAction.action.IsPressed()
            : (Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed);

        bool moving = moveInput.sqrMagnitude > 0.01f;
        isSprinting = sprintHeld && moving && !exhausted && energy > 0f;

        if (isSprinting)
        {
            energy -= energyDrain * Time.deltaTime;
            regenTimer = regenDelay;
        }
        else
        {
            regenTimer -= Time.deltaTime;
            if (regenTimer <= 0f) energy += energyRegen * Time.deltaTime;
        }

        energy = Mathf.Clamp(energy, 0f, maxEnergy);

        if (energy <= 0f) exhausted = true;                         // te cansaste
        if (exhausted && energy >= maxEnergy * 0.25f) exhausted = false; // ya puedes volver a correr
    }

    private void FixedUpdate()
    {
        // Durante un empujón dejamos que la física mueva al jugador
        if (controlLockTimer > 0f) return;

        // 2) MOVER con física en FixedUpdate (pasos de física fijos)
        Vector3 direction = GetMoveDirection();

        float currentSpeed = speed;
        if (isSprinting) currentSpeed *= sprintMultiplier;
        if (boostTimer > 0f) currentSpeed *= boostMultiplier;

        // Cambiamos la velocidad en X y Z, pero conservamos la Y (la gravedad y el salto)
        Vector3 velocity = direction * currentSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;

        // 3) GIRAR hacia donde caminamos (solo si nos estamos moviendo)
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    /// <summary>Power-up: multiplica la velocidad durante unos segundos.</summary>
    public void ApplySpeedBoost(float multiplier, float duration)
    {
        boostMultiplier = multiplier;
        boostTimer = duration;
        energy = maxEnergy; // de regalo: energía llena
        exhausted = false;
    }

    /// <summary>Empuja al jugador y le quita el control un momento.</summary>
    public void ApplyKnockback(Vector3 velocity, float duration)
    {
        rb.linearVelocity = velocity;
        controlLockTimer = duration;
    }

    /// <summary>Recarga la energía (por ejemplo al empezar un nivel).</summary>
    public void RefillEnergy()
    {
        energy = maxEnergy;
        exhausted = false;
        boostTimer = 0f;
        controlLockTimer = 0f;
    }

    /// <summary>
    /// Convierte el input 2D (WASD) en una dirección 3D relativa a la cámara.
    /// Así "W" siempre significa "hacia donde mira la cámara".
    /// </summary>
    private Vector3 GetMoveDirection()
    {
        Vector3 input = new Vector3(moveInput.x, 0f, moveInput.y);

        if (cameraTransform == null)
            return Vector3.ClampMagnitude(input, 1f);

        // Tomamos el frente y la derecha de la cámara, pero "aplanados" (sin inclinación vertical)
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 direction = camForward * input.z + camRight * input.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }
}
