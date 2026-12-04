using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MEJORA - Interfaz del juego (HUD) dibujada con OnGUI:
///   Arriba izquierda : corazones de vida, barra de energía y super velocidad.
///   Arriba centro    : nombre del nivel y tiempo restante (rojo si queda poco).
///   Arriba derecha   : monedas, puntos y récord.
///   Abajo            : barra de progreso del nivel.
///   Centro           : cuenta atrás, mensajes y "¡NIVEL COMPLETADO!" con estrellas.
///   Textos flotantes : "+10", "+20"... salen de cada pescado que recoges.
/// </summary>
public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerMovement playerMovement;

    // ---- Textos flotantes ("+10") ----
    private class FloatingText { public Vector3 pos; public string text; public Color color; public float age; }
    private static readonly List<FloatingText> floating = new List<FloatingText>();

    public static void AddFloatingText(Vector3 worldPos, string text, Color color)
    {
        floating.Add(new FloatingText { pos = worldPos, text = text, color = color });
    }

    private void Awake()
    {
        Instance = this;
        floating.Clear();
    }

    private void Update()
    {
        for (int i = floating.Count - 1; i >= 0; i--)
        {
            floating[i].age += Time.deltaTime;
            floating[i].pos += Vector3.up * 1.5f * Time.deltaTime;
            if (floating[i].age > 1.2f) floating.RemoveAt(i);
        }
    }

    private void DrawFloatingTexts()
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        foreach (var f in floating)
        {
            Vector3 sp = cam.WorldToScreenPoint(f.pos);
            if (sp.z < 0f) continue; // está detrás de la cámara
            float x = sp.x / MenuUI.Scale;
            float y = (Screen.height - sp.y) / MenuUI.Scale;
            Color c = f.color;
            c.a = Mathf.Clamp01(1.2f - f.age);
            MenuUI.Text(new Rect(x - 150, y - 30, 300, 60), f.text, 44, c);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (playerHealth == null || playerMovement == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null)
            {
                if (playerHealth == null) playerHealth = p.GetComponent<PlayerHealth>();
                if (playerMovement == null) playerMovement = p.GetComponent<PlayerMovement>();
            }
        }
    }

    private void OnGUI()
    {
        GUI.depth = 0;
        MenuUI.Begin();
        float w = MenuUI.VirtualWidth;
        float cx = w / 2f;
        LevelManager lm = LevelManager.Instance;

        DrawFloatingTexts();
        DrawLeftPanel();
        if (lm != null)
        {
            DrawCenterTop(lm, cx);
            DrawRightPanel(lm, w);
            DrawProgress(lm, cx);
            DrawCenterMessages(lm, cx);
        }
    }

    // ---------------- Vida y energía ----------------
    private void DrawLeftPanel()
    {
        MenuUI.Box(new Rect(20, 20, 400, 175), new Color(0f, 0f, 0f, 0.45f));

        if (playerHealth != null)
        {
            for (int i = 0; i < playerHealth.MaxHealth; i++)
                MenuUI.Heart(new Rect(40 + i * 70, 35, 60, 60), i < playerHealth.CurrentHealth);
        }

        if (playerMovement != null)
        {
            float t = playerMovement.Energy / Mathf.Max(1f, playerMovement.MaxEnergy);
            Color c = playerMovement.IsExhausted ? new Color(0.9f, 0.3f, 0.2f) : MenuUI.Blue;
            MenuUI.Text(new Rect(40, 105, 360, 30), playerMovement.IsExhausted ? "ENERGÍA (¡agotado!)" : "ENERGÍA  (Shift)", 22,
                        Color.white, TextAnchor.MiddleLeft);
            MenuUI.Bar(new Rect(40, 138, 360, 34), t, c);

            if (playerMovement.BoostTimeLeft > 0f)
                MenuUI.Text(new Rect(20, 205, 400, 40), "SUPER VELOCIDAD " + playerMovement.BoostTimeLeft.ToString("0.0") + " s",
                            26, MenuUI.Gold, TextAnchor.MiddleLeft);
        }

        // Aviso si algún enemigo está congelado
        foreach (var e in EnemyStateMachine.All)
        {
            if (e != null && e.IsFrozen)
            {
                MenuUI.Text(new Rect(20, 245, 400, 40), "PERRITOS CONGELADOS", 26, MenuUI.Blue, TextAnchor.MiddleLeft);
                break;
            }
        }
    }

    // ---------------- Nivel y tiempo ----------------
    private void DrawCenterTop(LevelManager lm, float cx)
    {
        MenuUI.Box(new Rect(cx - 230, 20, 460, 125), new Color(0f, 0f, 0f, 0.45f));
        MenuUI.Text(new Rect(cx - 230, 25, 460, 40), lm.LevelName, 26, Color.white);

        int seconds = Mathf.CeilToInt(lm.TimeLeft);
        string time = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        bool hurry = lm.TimeLeft < 15f && lm.CurrentPhase == LevelManager.Phase.Playing;
        // Parpadea en rojo los últimos 15 segundos
        Color tc = hurry && Mathf.Repeat(Time.unscaledTime * 2f, 1f) > 0.5f ? MenuUI.Red : Color.white;
        MenuUI.Text(new Rect(cx - 230, 62, 460, 75), time, 62, tc);
    }

    // ---------------- Monedas y puntos ----------------
    private void DrawRightPanel(LevelManager lm, float w)
    {
        Rect r = new Rect(w - 420, 20, 400, 175);
        MenuUI.Box(r, new Color(0f, 0f, 0f, 0.45f));

        MenuUI.Fish(new Rect(r.x + 14, r.y + 22, 70, 46));
        MenuUI.Text(new Rect(r.x + 90, r.y + 15, 300, 60), lm.CoinsCollected + " / " + lm.CoinsTotal, 44,
                    Color.white, TextAnchor.MiddleLeft);
        MenuUI.Text(new Rect(r.x + 20, r.y + 82, 360, 40), "PUNTOS: " + lm.Score, 30, MenuUI.Gold, TextAnchor.MiddleLeft);
        MenuUI.Text(new Rect(r.x + 20, r.y + 122, 360, 40), "RÉCORD: " + Mathf.Max(GameData.Record, lm.Score), 24,
                    new Color(0.85f, 0.85f, 0.85f), TextAnchor.MiddleLeft, false);

        // Combo: texto rosa grande y barrita que se vacía
        if (lm.Combo > 1)
        {
            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 12f) * 0.06f;
            MenuUI.Text(new Rect(r.x, r.yMax + 8, r.width, 60), "COMBO x" + lm.Combo, Mathf.RoundToInt(46 * pulse),
                        new Color(1f, 0.45f, 0.85f));
            MenuUI.Bar(new Rect(r.x + 60, r.yMax + 70, r.width - 120, 18), lm.ComboTimeLeft, new Color(1f, 0.45f, 0.85f));
        }

        // Estrellas ganadas hasta ahora
        MenuUI.Star(new Rect(r.x + 250, r.y + 125, 34, 34), true);
        MenuUI.Text(new Rect(r.x + 288, r.y + 122, 110, 40), lm.TotalStars + "/" + lm.MaxStars, 24, MenuUI.Gold, TextAnchor.MiddleLeft);
    }

    // ---------------- Progreso ----------------
    private void DrawProgress(LevelManager lm, float cx)
    {
        float t = lm.CoinsTotal > 0 ? (float)lm.CoinsCollected / lm.CoinsTotal : 0f;
        MenuUI.Bar(new Rect(cx - 400, 1020, 800, 34), t, MenuUI.Gold);
        MenuUI.Text(new Rect(cx - 400, 1020, 800, 34),
                    "Nivel " + (lm.LevelIndex + 1) + " de " + lm.LevelCount + "  ·  " + Mathf.RoundToInt(t * 100f) + "%",
                    22, Color.white);
    }

    // ---------------- Mensajes grandes ----------------
    private void DrawCenterMessages(LevelManager lm, float cx)
    {
        if (lm.CurrentPhase == LevelManager.Phase.Countdown)
        {
            MenuUI.Text(new Rect(0, 330, cx * 2f, 90), lm.LevelName, 64, Color.white);
            int n = Mathf.Max(1, Mathf.CeilToInt(lm.CountdownValue));
            // El número "late": empieza grande y se encoge
            float frac = lm.CountdownValue - Mathf.Floor(lm.CountdownValue);
            int size = Mathf.RoundToInt(150 + 80 * frac);
            MenuUI.Text(new Rect(0, 420, cx * 2f, 260), n.ToString(), size, MenuUI.Gold);
            MenuUI.Text(new Rect(0, 690, cx * 2f, 50), "Recoge todos los pescados dorados antes de que se acabe el tiempo", 30,
                        Color.white, TextAnchor.MiddleCenter, false);
            return;
        }

        if (lm.CurrentPhase == LevelManager.Phase.LevelComplete)
        {
            MenuUI.Box(new Rect(0, 300, cx * 2f, 440), new Color(0f, 0f, 0f, 0.55f));
            MenuUI.Text(new Rect(0, 315, cx * 2f, 120), "¡NIVEL COMPLETADO!", 90, MenuUI.Green);
            // Las estrellas aparecen una por una
            for (int i = 0; i < 3; i++)
            {
                bool earned = i < lm.LastStars;
                MenuUI.Star(new Rect(cx - 190 + i * 130, 440, 120, 120), earned);
            }
            MenuUI.Text(new Rect(0, 580, cx * 2f, 60), "Bonus de tiempo y vidas: +" + lm.LastBonus, 40, MenuUI.Gold);
            MenuUI.Text(new Rect(0, 645, cx * 2f, 60), "Puntos: " + lm.Score, 36, Color.white);
            return;
        }

        if (lm.MessageTimer > 0f && lm.CurrentPhase == LevelManager.Phase.Playing)
        {
            float alpha = Mathf.Clamp01(lm.MessageTimer * 2f);
            MenuUI.Text(new Rect(0, 300, cx * 2f, 120), lm.Message, 72, new Color(1f, 0.95f, 0.4f, alpha));
        }
    }
}
