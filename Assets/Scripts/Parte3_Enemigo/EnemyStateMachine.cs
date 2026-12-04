using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MEJORAS (Parte 6):
///  - Lista estática "All" con todos los enemigos vivos (para el HUD y los power-ups).
///  - SetSpeedMultiplier(): cada nivel / dificultad hace al enemigo más rápido.
///  - Freeze(): el power-up de hielo lo congela unos segundos (se pone azul).
///  - Al atacar empuja al jugador (knockback).
/// </summary>
/// PARTE 3 - Enemigo controlado por una Máquina de Estados (State Machine).
///
/// El enemigo SOLO puede estar en UN estado a la vez:
///   Patrol (Deambular) --(ve al jugador)-----------> Chase (Perseguir)
///   Chase              --(jugador muy cerca)-------> Attack (Atacar)
///   Attack             --(jugador se aleja)--------> Chase
///   Chase              --(pierde al jugador)-------> Patrol
///   Chase              --(jugador arriba de un cubo mucho rato)--> Patrol (se rinde)
///
/// El enemigo NO puede saltar: se mueve con un Rigidbody, así que choca con los cubos.
/// Si el jugador se sube a un cubo, el enemigo no lo alcanza y termina rindiéndose.
///
/// Cada estado tiene 3 momentos:
///   Enter  -> se ejecuta UNA vez al entrar al estado
///   Update -> se ejecuta cada frame mientras estamos en el estado
///   Exit   -> se ejecuta UNA vez al salir del estado
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class EnemyStateMachine : MonoBehaviour
{
    // Los estados posibles del enemigo
    public enum EnemyState { Patrol, Chase, Attack }

    [Header("Referencias")]
    [SerializeField] private Transform player;      // si está vacío, busca el objeto con tag "Player"
    [SerializeField] private Transform[] waypoints; // OPCIONAL. Si está vacío, el enemigo deambula al azar

    [Header("Deambular (cuando no hay waypoints)")]
    [SerializeField] private float wanderRadius = 10f;   // qué tan lejos de su casa puede ir
    [SerializeField] private float areaLimit = 18f;      // no elige puntos fuera de este cuadrado (-18..18)
    [SerializeField] private float pauseMin = 0.5f;      // se queda quieto un rato entre paseo y paseo
    [SerializeField] private float pauseMax = 2f;
    [SerializeField] private float maxTimeToPoint = 6f;  // si se atasca con un cubo, elige otro punto

    [Header("Velocidades")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private float chaseSpeed = 4.2f;    // un poco más lento que el jugador (5)
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Distancias")]
    [SerializeField] private float detectionRange = 8f;  // a esta distancia empieza a perseguir
    [SerializeField] private float loseRange = 13f;      // a esta distancia deja de perseguir
    [SerializeField] private float attackRange = 1.6f;   // a esta distancia ataca
    [SerializeField] private float maxReachHeight = 1f;  // si el jugador está más alto que esto, no lo alcanza

    [Header("Rendirse")]
    [SerializeField] private float giveUpTime = 3f;      // segundos esperando bajo un cubo antes de rendirse

    [Header("Ataque")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackCooldown = 1f;

    [Header("Colores de cada estado (todos rojos)")]
    [SerializeField] private Color patrolColor = new Color(0.75f, 0.08f, 0.08f); // rojo oscuro
    [SerializeField] private Color chaseColor  = new Color(1f, 0.15f, 0.10f);    // rojo brillante
    [SerializeField] private Color attackColor = new Color(1f, 0.35f, 0.30f);    // rojo claro (golpe)

    [Header("Sonidos (PARTE 4, opcional)")]
    [SerializeField] private AudioClip alertSound;  // suena al empezar a perseguir
    [SerializeField] private AudioClip attackSound; // suena al atacar

    [Header("Solo lectura: estado actual")]
    [SerializeField] private EnemyState currentState;

    [Header("MEJORA: perrito (modelo hecho con piezas)")]
    [SerializeField] private Renderer stateRenderer;  // pieza que cambia de color según el estado (el collar)
    [SerializeField] private GameObject alertIcon;    // signo "!" encima de la cabeza al perseguir

    [Header("MEJORA: empujón y congelado")]
    [SerializeField] private float attackKnockback = 6f;
    [SerializeField] private Color frozenColor = new Color(0.35f, 0.75f, 1f); // azul hielo

    // Para que otros scripts (por ejemplo el HUD) sepan qué hace el enemigo
    public EnemyState CurrentState => currentState;

    // MEJORA: todos los enemigos activos de la escena
    public static readonly List<EnemyStateMachine> All = new List<EnemyStateMachine>();

    private float speedMultiplier = 1f;
    private Renderer[] allRenderers;
    private MaterialPropertyBlock frozenBlock;
    private float frozenTimer;
    public bool IsFrozen => frozenTimer > 0f;

    private void OnEnable()  { if (!All.Contains(this)) All.Add(this); }
    private void OnDisable() { All.Remove(this); }

    /// <summary>1 = normal, 1.2 = 20% más rápido...</summary>
    public void SetSpeedMultiplier(float multiplier)
    {
        speedMultiplier = Mathf.Max(0.1f, multiplier);
    }

    /// <summary>Congela al enemigo: no se mueve ni ataca durante unos segundos.</summary>
    public void Freeze(float seconds)
    {
        frozenTimer = Mathf.Max(frozenTimer, seconds);
        moveSpeed = 0f;
        SetFrozenLook(true);
    }

    // Pinta TODO el perrito de azul hielo (o lo devuelve a la normalidad)
    private void SetFrozenLook(bool frozen)
    {
        if (alertIcon != null && frozen) alertIcon.SetActive(false);
        if (allRenderers == null) return;
        if (frozenBlock == null)
        {
            frozenBlock = new MaterialPropertyBlock();
            frozenBlock.SetColor("_BaseColor", frozenColor); // URP
            frozenBlock.SetColor("_Color", frozenColor);     // Built-in
        }
        foreach (var r in allRenderers)
            if (r != null) r.SetPropertyBlock(frozen ? frozenBlock : null);
        if (!frozen)
        {
            SetColor(StateColor());
            if (alertIcon != null) alertIcon.SetActive(currentState != EnemyState.Patrol);
        }
    }

    // Color que corresponde al estado actual (para volver a él al descongelarse)
    private Color StateColor()
    {
        switch (currentState)
        {
            case EnemyState.Chase:  return chaseColor;
            case EnemyState.Attack: return attackColor;
            default:                return patrolColor;
        }
    }

    private Rigidbody rb;
    private Renderer rend;
    private AudioSource audioSource;
    private PlayerHealth playerHealth;

    private Vector3 homePosition;     // donde empezó: alrededor de aquí deambula
    private Vector3 wanderTarget;
    private bool waiting;
    private float waitTimer;
    private float pointTimer;
    private int waypointIndex;

    private float lastAttackTime = -10f;
    private float unreachableTimer;   // cuánto tiempo lleva sin poder alcanzar al jugador

    // Lo que decide Update y aplica FixedUpdate (física)
    private Vector3 moveTarget;
    private float moveSpeed;
    private Vector3 lookTarget;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody>(); // por si el enemigo viene de una escena vieja
        rb.constraints = RigidbodyConstraints.FreezeRotation; // que no se caiga de lado
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    private void Start()
    {
        rend = stateRenderer != null ? stateRenderer : GetComponent<Renderer>();
        allRenderers = GetComponentsInChildren<Renderer>(true);
        audioSource = GetComponent<AudioSource>();
        homePosition = transform.position;

        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        if (player != null) playerHealth = player.GetComponent<PlayerHealth>();

        // Estado inicial
        currentState = EnemyState.Patrol;
        EnterState(currentState);
    }

    private void Update()
    {
        // MEJORA: congelado -> quieto hasta que se acabe el tiempo
        if (frozenTimer > 0f)
        {
            frozenTimer -= Time.deltaTime;
            moveSpeed = 0f;
            lookTarget = transform.position + transform.forward;
            if (frozenTimer <= 0f) SetFrozenLook(false);
            return;
        }

        // Cada frame ejecutamos SOLO la lógica del estado actual
        switch (currentState)
        {
            case EnemyState.Patrol: UpdatePatrol(); break;
            case EnemyState.Chase:  UpdateChase();  break;
            case EnemyState.Attack: UpdateAttack(); break;
        }
    }

    private void FixedUpdate()
    {
        // Movemos con física: así el enemigo CHOCA con los cubos y no puede subirlos
        Vector3 direction = moveTarget - transform.position;
        direction.y = 0f;

        Vector3 velocity = Vector3.zero;
        if (moveSpeed > 0f && direction.sqrMagnitude > 0.01f)
            velocity = direction.normalized * moveSpeed * speedMultiplier;

        velocity.y = rb.linearVelocity.y; // conservamos la gravedad
        rb.linearVelocity = velocity;

        // Girar hacia donde mira
        Vector3 look = lookTarget - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(look);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }

    // ------------------------------------------------------------------
    //  CAMBIO DE ESTADO: el único lugar donde se cambia currentState
    // ------------------------------------------------------------------
    private void ChangeState(EnemyState newState)
    {
        if (newState == currentState) return;

        ExitState(currentState);
        currentState = newState;
        EnterState(currentState);
    }

    private void EnterState(EnemyState state)
    {
        switch (state)
        {
            case EnemyState.Patrol:
                SetColor(patrolColor);
                PickWanderPoint();
                break;
            case EnemyState.Chase:
                SetColor(chaseColor);
                PlaySound(alertSound);
                unreachableTimer = 0f;
                break;
            case EnemyState.Attack:
                SetColor(attackColor);
                break;
        }
        // El "!" aparece cuando el perrito te ha visto
        if (alertIcon != null) alertIcon.SetActive(state != EnemyState.Patrol);
    }

    private void ExitState(EnemyState state)
    {
        // Aquí podríamos detener animaciones, efectos, etc.
        moveSpeed = 0f;
    }

    // ------------------------------------------------------------------
    //  LÓGICA DE CADA ESTADO
    // ------------------------------------------------------------------
    private void UpdatePatrol()
    {
        // Transición: si el jugador está cerca Y a su alcance (no arriba de un cubo), perseguimos
        if (DistanceToPlayer() < detectionRange && PlayerIsReachable())
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        if (waypoints != null && waypoints.Length > 0)
            PatrolWaypoints();
        else
            Wander();
    }

    // Recorre los waypoints en orden (como en la versión anterior)
    private void PatrolWaypoints()
    {
        Transform target = waypoints[waypointIndex];
        SetMove(target.position, patrolSpeed);

        if (FlatDistance(transform.position, target.position) < 0.3f)
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    // Camina a un punto al azar, descansa un momento y elige otro
    private void Wander()
    {
        if (waiting)
        {
            moveSpeed = 0f;
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f) PickWanderPoint();
            return;
        }

        SetMove(wanderTarget, patrolSpeed);
        pointTimer += Time.deltaTime;

        bool arrived = FlatDistance(transform.position, wanderTarget) < 0.5f;
        bool stuck = pointTimer > maxTimeToPoint; // probablemente un cubo le tapa el camino
        if (arrived || stuck)
        {
            waiting = true;
            waitTimer = Random.Range(pauseMin, pauseMax);
        }
    }

    private void PickWanderPoint()
    {
        Vector2 random = Random.insideUnitCircle * wanderRadius;
        Vector3 point = homePosition + new Vector3(random.x, 0f, random.y);
        point.x = Mathf.Clamp(point.x, -areaLimit, areaLimit);
        point.z = Mathf.Clamp(point.z, -areaLimit, areaLimit);

        wanderTarget = point;
        waiting = false;
        pointTimer = 0f;
    }

    private void UpdateChase()
    {
        float distance = DistanceToPlayer();

        // Transición: el jugador se escapó lejos
        if (distance > loseRange) { ChangeState(EnemyState.Patrol); return; }

        // Transición: el jugador está arriba de un cubo -> espera abajo y luego se rinde
        if (!PlayerIsReachable())
        {
            unreachableTimer += Time.deltaTime;
            if (unreachableTimer > giveUpTime) { ChangeState(EnemyState.Patrol); return; }
        }
        else
        {
            unreachableTimer = 0f;
        }

        // Transición: lo tenemos al lado
        if (distance < attackRange && PlayerIsReachable()) { ChangeState(EnemyState.Attack); return; }

        SetMove(player.position, chaseSpeed);
    }

    private void UpdateAttack()
    {
        // Transición: si el jugador se aleja o se sube a un cubo, volvemos a perseguir
        if (DistanceToPlayer() > attackRange || !PlayerIsReachable())
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        moveSpeed = 0f;
        lookTarget = player.position;

        // Atacamos cada cierto tiempo (cooldown)
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            PlaySound(attackSound);
            if (playerHealth != null) playerHealth.TakeDamage(damage, transform.position, attackKnockback);
        }
    }

    // ------------------------------------------------------------------
    //  FUNCIONES DE AYUDA
    // ------------------------------------------------------------------
    private void SetMove(Vector3 target, float speed)
    {
        moveTarget = target;
        moveSpeed = speed;
        lookTarget = target;
    }

    private float DistanceToPlayer()
    {
        if (player == null) return Mathf.Infinity;
        return FlatDistance(transform.position, player.position);
    }

    // ¿El jugador está a la misma altura que nosotros? (si está sobre un cubo, NO)
    private bool PlayerIsReachable()
    {
        if (player == null) return false;
        return player.position.y - transform.position.y < maxReachHeight;
    }

    // Distancia ignorando la altura (Y)
    private float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    private void SetColor(Color color)
    {
        if (rend != null) rend.material.color = color;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
    }

    // Dibuja los rangos en la vista Scene al seleccionar al enemigo
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, loseRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Vector3 home = Application.isPlaying ? homePosition : transform.position;
        Gizmos.DrawWireSphere(home, wanderRadius);
    }
}
