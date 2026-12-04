using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MEJORA - Sistema de NIVELES, PUNTUACIÓN y TIEMPO.
///
/// Cada nivel:
///   - Cuenta atrás 3, 2, 1, ¡YA!
///   - Aparecen monedas y power-ups en puntos al azar.
///   - Aparecen N enemigos (copias del enemigo "plantilla"), cada nivel más rápidos.
///   - Se activan obstáculos nuevos (nivel 2: aspas, nivel 3: pinchos).
///   - Cambia la luz (día -> atardecer -> noche).
///   - Hay un tiempo límite. Si se acaba: Game Over.
///   - Al recoger todas las monedas: bonus por tiempo y vidas, y pasas al siguiente.
/// Al terminar el último nivel: pantalla de VICTORIA.
///
/// Versión GATITO:
///   - Las monedas son PESCADOS DORADOS.
///   - COMBO: si coges pescados seguidos (menos de 2,5 s entre uno y otro) valen x2, x3... hasta x5.
///   - ESTRELLAS: al terminar cada nivel ganas 1, 2 o 3 estrellas según el tiempo que sobró.
///   - El cielo cambia en cada nivel (día, atardecer, noche estrellada).
/// </summary>
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [System.Serializable]
    public class LevelConfig
    {
        public string name = "Nivel";
        public int coins = 8;
        public int enemies = 1;
        public float timeLimit = 90f;
        public float enemySpeed = 1f;
        public bool freezePowerUp = false;
        public Color lightColor = Color.white;
        public float lightIntensity = 1.2f;
        public Color fogColor = new Color(0.7f, 0.8f, 0.9f);
        public float fogDensity = 0.004f;
        public Color skyTint = new Color(0.5f, 0.6f, 0.9f);
        public float skyExposure = 1.3f;
    }

    [Header("Niveles (puedes cambiarlos en el Inspector)")]
    [SerializeField] private LevelConfig[] levels =
    {
        new LevelConfig { name = "NIVEL 1 · EL PRADO",    coins = 8,  enemies = 1, timeLimit = 100f, enemySpeed = 1.0f,
                          freezePowerUp = false, lightColor = new Color(1f, 0.96f, 0.88f), lightIntensity = 1.3f,
                          fogColor = new Color(0.75f, 0.85f, 0.95f), fogDensity = 0.003f,
                          skyTint = new Color(0.45f, 0.62f, 1f), skyExposure = 1.35f },
        new LevelConfig { name = "NIVEL 2 · ATARDECER",   coins = 11, enemies = 2, timeLimit = 110f, enemySpeed = 1.1f,
                          freezePowerUp = true,  lightColor = new Color(1f, 0.62f, 0.35f), lightIntensity = 1.0f,
                          fogColor = new Color(0.95f, 0.6f, 0.4f),  fogDensity = 0.008f,
                          skyTint = new Color(1f, 0.55f, 0.45f), skyExposure = 1.0f },
        new LevelConfig { name = "NIVEL 3 · LA NOCHE",    coins = 14, enemies = 3, timeLimit = 120f, enemySpeed = 1.2f,
                          freezePowerUp = true,  lightColor = new Color(0.55f, 0.65f, 1f), lightIntensity = 0.6f,
                          fogColor = new Color(0.08f, 0.1f, 0.2f),  fogDensity = 0.008f,
                          skyTint = new Color(0.15f, 0.2f, 0.55f), skyExposure = 0.25f },
    };

    [Header("Referencias de la escena")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject enemyTemplate;         // enemigo desactivado que se copia
    [SerializeField] private Transform[] enemySpawnPoints;
    [SerializeField] private Transform[] itemSpawnPoints;      // donde pueden salir monedas y power-ups
    [SerializeField] private GameObject obstaclesLevel2;       // se activan desde el nivel 2
    [SerializeField] private GameObject obstaclesLevel3;       // se activan desde el nivel 3
    [SerializeField] private Light sun;
    [SerializeField] private GameObject nightDecoration;       // estrellas y luciérnagas: solo en el último nivel

    [Header("Materiales de los objetos")]
    [SerializeField] private Material coinMaterial;
    [SerializeField] private Material heartMaterial;
    [SerializeField] private Material speedMaterial;
    [SerializeField] private Material freezeMaterial;
    [SerializeField] private Material darkMaterial;            // ojos del pescado
    [SerializeField] private Material potMaterial;             // maceta de la hierba gatera

    [Header("Puntos")]
    [SerializeField] private int pointsPerCoin = 10;
    [SerializeField] private int pointsPerPowerUp = 5;
    [SerializeField] private int bonusPerSecond = 2;
    [SerializeField] private int bonusPerHeart = 25;
    [SerializeField] private float comboWindow = 2.5f;
    [SerializeField] private int maxCombo = 5;

    public enum Phase { Countdown, Playing, LevelComplete, Finished }

    // ---- Lo que lee el HUD ----
    public Phase CurrentPhase { get; private set; }
    public int LevelIndex { get; private set; }
    public int LevelCount => levels.Length;
    public string LevelName => levels[LevelIndex].name;
    public int Score { get; private set; }
    public int CoinsCollected { get; private set; }
    public int CoinsTotal { get; private set; }
    public float TimeLeft { get; private set; }
    public float CountdownValue { get; private set; }
    public int LastBonus { get; private set; }
    public string Message { get; private set; }
    public float MessageTimer { get; private set; }
    public bool CanPause => CurrentPhase == Phase.Playing;
    public int Combo { get; private set; }
    public float ComboTimeLeft => comboTimer / comboWindow;   // 0..1 para la barrita del HUD
    public int LastStars { get; private set; }
    public int TotalStars { get; private set; }
    public int MaxStars => levels.Length * 3;
    public float LevelTimeLimit { get; private set; }

    private float comboTimer;
    private Material skyInstance;

    private Vector3 playerStart;
    private PlayerHealth playerHealth;
    private PlayerMovement playerMovement;
    private Rigidbody playerRb;
    private readonly List<GameObject> spawned = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");
            if (found != null) player = found.transform;
        }
        if (player != null)
        {
            playerStart = player.position;
            playerHealth = player.GetComponent<PlayerHealth>();
            playerMovement = player.GetComponent<PlayerMovement>();
            playerRb = player.GetComponent<Rigidbody>();
        }
        if (enemyTemplate != null) enemyTemplate.SetActive(false);

        // Copiamos el cielo para poder cambiarlo sin modificar el archivo del material
        if (RenderSettings.skybox != null)
        {
            skyInstance = new Material(RenderSettings.skybox);
            RenderSettings.skybox = skyInstance;
        }

        StartLevel(0);
    }

    private void Update()
    {
        if (MessageTimer > 0f) MessageTimer -= Time.unscaledDeltaTime;

        switch (CurrentPhase)
        {
            case Phase.Countdown:
                // Usamos tiempo "unscaled" porque durante la cuenta atrás el juego está congelado
                int before = Mathf.CeilToInt(CountdownValue);
                CountdownValue -= Time.unscaledDeltaTime;
                int after = Mathf.CeilToInt(CountdownValue);
                if (after != before && after > 0) AudioManager.PlayStatic(AudioManager.Sfx.Beep);

                if (CountdownValue <= 0f)
                {
                    CurrentPhase = Phase.Playing;
                    Time.timeScale = 1f;
                    ShowMessage("¡YA!", 0.8f);
                    AudioManager.PlayStatic(AudioManager.Sfx.LevelUp);
                }
                break;

            case Phase.Playing:
                if (comboTimer > 0f)
                {
                    comboTimer -= Time.deltaTime;
                    if (comboTimer <= 0f) Combo = 0;
                }
                TimeLeft -= Time.deltaTime;
                if (TimeLeft <= 0f)
                {
                    TimeLeft = 0f;
                    CurrentPhase = Phase.Finished;
                    if (GameMenu.Instance != null) GameMenu.Instance.ShowGameOver("¡Se acabó el tiempo!");
                }
                break;
        }
    }

    // ------------------------------------------------------------------
    //  NIVELES
    // ------------------------------------------------------------------
    private void StartLevel(int index)
    {
        LevelIndex = Mathf.Clamp(index, 0, levels.Length - 1);
        LevelConfig cfg = levels[LevelIndex];

        // 1) Limpiar lo del nivel anterior
        foreach (var go in spawned) if (go != null) Destroy(go);
        spawned.Clear();

        // 2) Jugador al inicio
        if (player != null)
        {
            player.position = playerStart;
            if (playerRb != null)
            {
                playerRb.position = playerStart;
                playerRb.linearVelocity = Vector3.zero;
            }
        }
        if (playerMovement != null) playerMovement.RefillEnergy();

        // 3) Obstáculos del nivel
        if (obstaclesLevel2 != null) obstaclesLevel2.SetActive(LevelIndex >= 1);
        if (obstaclesLevel3 != null) obstaclesLevel3.SetActive(LevelIndex >= 2);

        // 4) Ambiente (luz y niebla)
        if (sun != null)
        {
            sun.color = cfg.lightColor;
            sun.intensity = cfg.lightIntensity;
        }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = cfg.fogColor;
        RenderSettings.fogDensity = cfg.fogDensity;
        if (skyInstance != null)
        {
            if (skyInstance.HasProperty("_SkyTint")) skyInstance.SetColor("_SkyTint", cfg.skyTint);
            if (skyInstance.HasProperty("_Exposure")) skyInstance.SetFloat("_Exposure", cfg.skyExposure);
        }
        RenderSettings.ambientIntensity = Mathf.Lerp(0.5f, 1.1f, Mathf.InverseLerp(0.25f, 1.35f, cfg.skyExposure));
        if (nightDecoration != null) nightDecoration.SetActive(LevelIndex == levels.Length - 1);

        // 5) Enemigos
        SpawnEnemies(cfg);

        // 6) Monedas y power-ups
        SpawnItems(cfg);

        // 7) Tiempo y cuenta atrás
        CoinsCollected = 0;
        CoinsTotal = cfg.coins;
        TimeLeft = cfg.timeLimit * GameData.TimeMultiplier;
        LevelTimeLimit = TimeLeft;
        Combo = 0;
        comboTimer = 0f;
        CountdownValue = 3f;
        CurrentPhase = Phase.Countdown;
        Time.timeScale = 0f;
        ShowMessage(cfg.name, 3f);
        AudioManager.PlayStatic(AudioManager.Sfx.Beep);
    }

    private void SpawnEnemies(LevelConfig cfg)
    {
        if (enemyTemplate == null || enemySpawnPoints == null || enemySpawnPoints.Length == 0) return;

        for (int i = 0; i < cfg.enemies; i++)
        {
            Transform point = enemySpawnPoints[i % enemySpawnPoints.Length];
            GameObject enemy = Instantiate(enemyTemplate, point.position, point.rotation);
            enemy.name = "Enemigo_" + (i + 1);

            var ai = enemy.GetComponent<EnemyStateMachine>();
            if (ai != null) ai.SetSpeedMultiplier(cfg.enemySpeed * GameData.EnemySpeedMultiplier);

            enemy.SetActive(true);
            spawned.Add(enemy);
        }
    }

    private void SpawnItems(LevelConfig cfg)
    {
        if (itemSpawnPoints == null || itemSpawnPoints.Length == 0) return;

        // Mezclamos los puntos (algoritmo de Fisher-Yates) para que cada partida sea distinta
        List<Transform> points = new List<Transform>(itemSpawnPoints);
        for (int i = points.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (points[i], points[j]) = (points[j], points[i]);
        }

        int next = 0;
        int coins = Mathf.Min(cfg.coins, points.Count);
        for (int i = 0; i < coins; i++) CreateItem(CollectibleType.Coin, points[next++].position);

        if (next < points.Count) CreateItem(CollectibleType.Heart, points[next++].position);
        if (next < points.Count) CreateItem(CollectibleType.SpeedBoost, points[next++].position);
        if (cfg.freezePowerUp && next < points.Count) CreateItem(CollectibleType.Freeze, points[next++].position);

        CoinsTotal = coins;
    }

    // Crea la forma de cada objeto con primitivas de Unity (todo dentro de un objeto "raíz")
    private void CreateItem(CollectibleType type, Vector3 position)
    {
        GameObject item = new GameObject();
        item.transform.position = position;
        Transform t = item.transform;

        switch (type)
        {
            case CollectibleType.Coin: // PESCADO DORADO
                item.name = "Pescado";
                AddPart(item, PrimitiveType.Sphere, new Vector3(0f, 0f, 0f),       new Vector3(0.22f, 0.42f, 0.7f), coinMaterial);
                AddPart(item, PrimitiveType.Cube,   new Vector3(0f, 0f, -0.42f),   new Vector3(0.05f, 0.3f, 0.3f),  coinMaterial, new Vector3(45f, 0f, 0f));
                AddPart(item, PrimitiveType.Cube,   new Vector3(0f, 0.2f, -0.05f), new Vector3(0.04f, 0.15f, 0.25f), coinMaterial, new Vector3(30f, 0f, 0f));
                AddPart(item, PrimitiveType.Sphere, new Vector3(0.1f, 0.06f, 0.2f),  Vector3.one * 0.08f, darkMaterial);
                AddPart(item, PrimitiveType.Sphere, new Vector3(-0.1f, 0.06f, 0.2f), Vector3.one * 0.08f, darkMaterial);
                t.rotation = Quaternion.Euler(0f, 90f, 0f);
                break;

            case CollectibleType.Heart: // CORAZÓN de verdad: dos esferas + un cubo girado
                item.name = "Corazon";
                AddPart(item, PrimitiveType.Sphere, new Vector3(-0.15f, 0.1f, 0f), new Vector3(0.4f, 0.4f, 0.25f), heartMaterial);
                AddPart(item, PrimitiveType.Sphere, new Vector3(0.15f, 0.1f, 0f),  new Vector3(0.4f, 0.4f, 0.25f), heartMaterial);
                AddPart(item, PrimitiveType.Cube,   new Vector3(0f, -0.08f, 0f),   new Vector3(0.38f, 0.38f, 0.22f), heartMaterial, new Vector3(0f, 0f, 45f));
                break;

            case CollectibleType.SpeedBoost: // HIERBA GATERA en su maceta
                item.name = "HierbaGatera";
                AddPart(item, PrimitiveType.Cylinder, new Vector3(0f, -0.2f, 0f), new Vector3(0.38f, 0.15f, 0.38f), potMaterial);
                AddPart(item, PrimitiveType.Sphere, new Vector3(0f, 0.08f, 0f),      new Vector3(0.3f, 0.4f, 0.3f), speedMaterial);
                AddPart(item, PrimitiveType.Sphere, new Vector3(0.13f, 0.02f, 0.05f), new Vector3(0.22f, 0.3f, 0.22f), speedMaterial);
                AddPart(item, PrimitiveType.Sphere, new Vector3(-0.12f, 0.0f, -0.06f), new Vector3(0.22f, 0.28f, 0.22f), speedMaterial);
                break;

            default: // CUBITO DE HIELO: congela a los perritos
                item.name = "Hielo";
                AddPart(item, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.5f, freezeMaterial, new Vector3(45f, 0f, 45f));
                AddPart(item, PrimitiveType.Cube, Vector3.zero, Vector3.one * 0.38f, freezeMaterial, new Vector3(0f, 45f, 0f));
                break;
        }

        // Una esfera "trigger" fácil de tocar
        SphereCollider trigger = item.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.7f;

        Collectible c = item.AddComponent<Collectible>();
        c.type = type;
        spawned.Add(item);
    }

    private static void AddPart(GameObject parent, PrimitiveType shape, Vector3 localPos, Vector3 localScale, Material mat,
                                Vector3? localEuler = null)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        DestroyImmediate(part.GetComponent<Collider>());
        part.transform.SetParent(parent.transform, false);
        part.transform.localPosition = localPos;
        part.transform.localScale = localScale;
        if (localEuler.HasValue) part.transform.localRotation = Quaternion.Euler(localEuler.Value);
        SetMaterial(part, mat);
    }

    private static void SetMaterial(GameObject go, Material mat)
    {
        if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
    }

    // ------------------------------------------------------------------
    //  RECOGER OBJETOS (lo llama Collectible)
    // ------------------------------------------------------------------
    public bool OnCollected(Collectible item, GameObject who)
    {
        if (CurrentPhase != Phase.Playing) return false;

        switch (item.type)
        {
            case CollectibleType.Coin:
                CoinsCollected++;
                // COMBO: si el anterior fue hace poco, este vale más
                Combo = comboTimer > 0f ? Mathf.Min(Combo + 1, maxCombo) : 1;
                comboTimer = comboWindow;
                int points = pointsPerCoin * Combo;
                AddScore(points);
                GameHUD.AddFloatingText(item.transform.position, "+" + points, Combo > 1 ? new Color(1f, 0.5f, 0.9f) : new Color(1f, 0.85f, 0.2f));
                if (Combo > 1) ShowMessage("¡COMBO x" + Combo + "!", 1f);
                AudioManager.PlayStatic(AudioManager.Sfx.Coin);
                if (CoinsCollected >= CoinsTotal) StartCoroutine(LevelCompleteRoutine());
                return true;

            case CollectibleType.Heart:
                if (playerHealth == null || !playerHealth.Heal(1)) return false; // vida llena: no se recoge
                AddScore(pointsPerPowerUp);
                AudioManager.PlayStatic(AudioManager.Sfx.PowerUp);
                GameHUD.AddFloatingText(item.transform.position, "+1 VIDA", new Color(1f, 0.4f, 0.5f));
                ShowMessage("+1 VIDA", 1.5f);
                return true;

            case CollectibleType.SpeedBoost:
                if (playerMovement != null) playerMovement.ApplySpeedBoost(1.5f, 6f);
                AddScore(pointsPerPowerUp);
                AudioManager.PlayStatic(AudioManager.Sfx.PowerUp);
                ShowMessage("¡HIERBA GATERA! SUPER VELOCIDAD", 1.5f);
                return true;

            case CollectibleType.Freeze:
                foreach (var enemy in EnemyStateMachine.All) enemy.Freeze(5f);
                AddScore(pointsPerPowerUp);
                AudioManager.PlayStatic(AudioManager.Sfx.PowerUp);
                ShowMessage("¡PERRITOS CONGELADOS!", 1.5f);
                return true;
        }
        return false;
    }

    public void AddScore(int points)
    {
        Score += points;
    }

    public void ShowMessage(string text, float seconds)
    {
        Message = text;
        MessageTimer = seconds;
    }

    private IEnumerator LevelCompleteRoutine()
    {
        CurrentPhase = Phase.LevelComplete;

        // Bonus: segundos que sobraron + vidas que te quedan
        int lives = playerHealth != null ? playerHealth.CurrentHealth : 0;
        LastBonus = Mathf.CeilToInt(TimeLeft) * bonusPerSecond + lives * bonusPerHeart;
        AddScore(LastBonus);

        // Estrellas según el tiempo que sobró
        float frac = LevelTimeLimit > 0f ? TimeLeft / LevelTimeLimit : 0f;
        LastStars = frac >= 0.5f ? 3 : (frac >= 0.25f ? 2 : 1);
        TotalStars += LastStars;
        Combo = 0;

        Time.timeScale = 0f;
        AudioManager.PlayStatic(AudioManager.Sfx.LevelUp);

        yield return new WaitForSecondsRealtime(3f);

        if (LevelIndex + 1 < levels.Length)
        {
            StartLevel(LevelIndex + 1);
        }
        else
        {
            CurrentPhase = Phase.Finished;
            if (GameMenu.Instance != null) GameMenu.Instance.ShowVictory();
        }
    }
}
