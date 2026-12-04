using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// PARTE 2 - Salto usando un Raycast para saber si estamos en el suelo.
/// Solo se puede saltar si el rayo que lanzamos hacia abajo toca algo,
/// así evitamos el doble salto en el aire.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerJump : MonoBehaviour
{
    [Header("Input (arrastra aquí la acción Player/Jump)")]
    [SerializeField] private InputActionReference jumpAction;

    [Header("Salto")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float jumpCooldown = 0.2f; // tiempo mínimo entre saltos

    [Header("Detección de suelo (Raycast)")]
    // El rayo sale del centro del jugador. Una cápsula mide 2 de alto,
    // así que el centro está a 1 del suelo: usamos 1.1 para tener un poco de margen.
    [SerializeField] private float rayLength = 1.1f;
    [SerializeField] private LayerMask groundLayer = ~0; // por defecto: todas las capas

    [Header("Sonido (PARTE 4, opcional)")]
    [SerializeField] private AudioClip jumpSound;

    private Rigidbody rb;
    private AudioSource audioSource;
    private float lastJumpTime = -10f;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>(); // puede ser null si aún no lo añadimos
    }

    private void OnEnable()
    {
        jumpAction.action.Enable();
        jumpAction.action.performed += OnJump; // nos "suscribimos" al evento de presionar saltar
    }

    private void OnDisable()
    {
        jumpAction.action.performed -= OnJump; // siempre hay que desuscribirse
    }

    private void Update()
    {
        isGrounded = CheckGround();
    }

    /// <summary>
    /// Lanza un rayo invisible hacia abajo. Si choca con algo, estamos en el suelo.
    /// Nota: un Raycast no detecta el collider dentro del cual empieza,
    /// por eso no choca con el propio jugador.
    /// </summary>
    private bool CheckGround()
    {
        return Physics.Raycast(transform.position, Vector3.down, rayLength,
                               groundLayer, QueryTriggerInteraction.Ignore);
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        // Si el juego está en pausa (menú abierto) no saltamos
        if (Time.timeScale == 0f) return;

        // Justo después de saltar el rayo todavía toca el suelo durante unos frames,
        // por eso también pedimos que haya pasado un pequeño tiempo desde el último salto.
        bool cooldownReady = Time.time >= lastJumpTime + jumpCooldown;

        if (CheckGround() && cooldownReady)
        {
            // Reiniciamos la velocidad vertical para que todos los saltos tengan la misma altura
            Vector3 v = rb.linearVelocity;
            v.y = 0f;
            rb.linearVelocity = v;

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            lastJumpTime = Time.time;

            PlayJumpSound();
        }
    }

    private void PlayJumpSound()
    {
        if (audioSource != null && jumpSound != null)
            audioSource.PlayOneShot(jumpSound);
    }

    // Dibuja el rayo en la vista Scene: verde = en el suelo, rojo = en el aire
    private void OnDrawGizmos()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * rayLength);
    }
}
