using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// PARTE 3 - Vida del jugador. El enemigo llama a TakeDamage() cuando ataca.
/// Si la vida llega a 0 (o el jugador se cae del mapa) aparece la pantalla de
/// "Game Over" del GameMenu. Si no hay GameMenu en la escena, se reinicia la escena.
///
/// MEJORAS:
///  - Invulnerabilidad breve después de un golpe (el jugador parpadea).
///  - Empujón (knockback) al recibir daño de enemigos u obstáculos.
///  - Heal(): el power-up del corazón devuelve vida.
///  - El HUD ahora lo dibuja GameHUD (si no existe, se dibuja aquí el texto de vida).
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float fallLimitY = -10f; // si caemos por debajo de esta altura, perdemos

    [Header("MEJORA: invulnerabilidad tras un golpe")]
    [SerializeField] private float invulnerableTime = 1.2f;

    [Header("Sonido (PARTE 4, opcional)")]
    [SerializeField] private AudioClip hurtSound;

    private int currentHealth;
    private bool dead;
    private float hurtFlash; // para pintar la pantalla de rojo un instante al recibir un golpe
    private float invulTimer;
    private AudioSource audioSource;
    private Texture2D flashTexture;
    private Renderer[] renderers;
    private PlayerMovement movement;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => dead;
    public bool IsInvulnerable => invulTimer > 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        renderers = GetComponentsInChildren<Renderer>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (hurtFlash > 0f) hurtFlash -= Time.deltaTime;

        if (invulTimer > 0f)
        {
            invulTimer -= Time.deltaTime;
            // Parpadeo: encendido/apagado cada 0,1 s
            bool visible = invulTimer <= 0f || Mathf.Repeat(invulTimer, 0.2f) > 0.1f;
            SetVisible(visible);
        }

        if (!dead && transform.position.y < fallLimitY)
        {
            currentHealth = 0;
            Die("¡Te caíste del mapa!");
        }
    }

    public void TakeDamage(int amount)
    {
        TryDamage(amount);
    }

    /// <summary>Daño + empujón alejándote del punto "source".</summary>
    public void TakeDamage(int amount, Vector3 source, float knockbackForce)
    {
        if (!TryDamage(amount)) return;
        if (movement == null || knockbackForce <= 0f) return;

        Vector3 dir = transform.position - source;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = -transform.forward;
        dir.Normalize();

        movement.ApplyKnockback(dir * knockbackForce + Vector3.up * 3f, 0.3f);
    }

    // Devuelve true si el golpe se aplicó (no estábamos muertos ni invulnerables)
    private bool TryDamage(int amount)
    {
        if (dead || invulTimer > 0f) return false;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        hurtFlash = 0.25f;
        invulTimer = invulnerableTime;

        if (audioSource != null && hurtSound != null)
            audioSource.PlayOneShot(hurtSound);

        if (currentHealth <= 0)
            Die("¡Un perrito te atrapó!");

        return true;
    }

    /// <summary>Suma vida. Devuelve false si ya tenías la vida llena.</summary>
    public bool Heal(int amount)
    {
        if (dead || currentHealth >= maxHealth) return false;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        return true;
    }

    private void SetVisible(bool visible)
    {
        if (renderers == null) return;
        foreach (var r in renderers)
            if (r != null) r.enabled = visible;
    }

    private void Die(string reason)
    {
        if (dead) return;
        dead = true;
        SetVisible(true);

        if (GameMenu.Instance != null)
            GameMenu.Instance.ShowGameOver(reason);  // pantalla de Game Over
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // reinicio directo
    }

    // OnGUI: forma rápida de mostrar texto en pantalla sin crear un Canvas
    private void OnGUI()
    {
        MenuUI.Begin();

        // Destello rojo al recibir daño
        if (hurtFlash > 0f)
        {
            if (flashTexture == null) flashTexture = MenuUI.MakeTexture(new Color(1f, 0f, 0f, 1f));
            Color old = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, hurtFlash * 1.2f);
            GUI.DrawTexture(new Rect(0, 0, MenuUI.VirtualWidth, MenuUI.ReferenceHeight), flashTexture);
            GUI.color = old;
        }

        // Si no hay HUD nuevo en la escena, mostramos el texto de vida de siempre
        if (GameHUD.Instance == null)
            MenuUI.Hud(new Rect(30, 25, 420, 60), "Vida: " + currentHealth + " / " + maxHealth);
    }
}
