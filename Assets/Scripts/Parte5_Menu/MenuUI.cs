using UnityEngine;

/// <summary>
/// PARTE 5 - Estilos compartidos para los menús hechos con OnGUI (IMGUI).
/// No necesita Canvas, TextMeshPro ni EventSystem: funciona en cualquier proyecto.
///
/// Todo se dibuja en una pantalla "virtual" de 1080 px de alto, y se escala
/// a la resolución real, así los menús se ven igual en cualquier tamaño de ventana.
/// </summary>
public static class MenuUI
{
    public const float ReferenceHeight = 1080f;

    public static float Scale => Screen.height / ReferenceHeight;
    public static float VirtualWidth => Screen.width / Scale;

    // Colores del juego
    public static readonly Color Green = new Color(0.25f, 0.85f, 0.35f);
    public static readonly Color Red   = new Color(0.95f, 0.20f, 0.20f);

    private static GUIStyle title, subtitle, button, body, hud, alert, label;
    private static Texture2D texDim, texPanel, texButton, texButtonHover, texButtonActive, texHud;
    private static Texture2D texWhite, texHeart, texCircle, texStar; // MEJORA

    /// <summary>Llamar al inicio de cada OnGUI.</summary>
    public static void Begin()
    {
        CreateStyles();
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Scale, Scale, 1f));
    }

    // ---------------- Dibujos listos para usar ----------------

    public static void DimScreen()
    {
        GUI.DrawTexture(new Rect(0, 0, VirtualWidth, ReferenceHeight), texDim);
    }

    public static void Panel(Rect r)
    {
        GUI.DrawTexture(r, texPanel);
    }

    public static void Title(Rect r, string text, Color color)
    {
        // Sombra + texto
        Color old = title.normal.textColor;
        title.normal.textColor = new Color(0f, 0f, 0f, 0.6f);
        GUI.Label(new Rect(r.x + 4, r.y + 4, r.width, r.height), text, title);
        title.normal.textColor = color;
        GUI.Label(r, text, title);
        title.normal.textColor = old;
    }

    public static void Subtitle(Rect r, string text) => GUI.Label(r, text, subtitle);
    public static void Body(Rect r, string text) => GUI.Label(r, text, body);
    // MEJORA: los botones suenan al pulsarlos
    public static bool Button(Rect r, string text)
    {
        bool pressed = GUI.Button(r, text, button);
        if (pressed) AudioManager.PlayStatic(AudioManager.Sfx.Click);
        return pressed;
    }

    // ---------------- MEJORA: piezas para el HUD ----------------

    public static readonly Color Gold = new Color(1f, 0.82f, 0.15f);
    public static readonly Color Blue = new Color(0.35f, 0.70f, 1f);

    /// <summary>Rectángulo de un color.</summary>
    public static void Box(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, texWhite);
        GUI.color = old;
    }

    /// <summary>Barra de progreso (t entre 0 y 1).</summary>
    public static void Bar(Rect r, float t, Color fill)
    {
        Box(r, new Color(0f, 0f, 0f, 0.6f));
        Box(new Rect(r.x + 4, r.y + 4, (r.width - 8) * Mathf.Clamp01(t), r.height - 8), fill);
    }

    /// <summary>Corazón lleno (rojo) o vacío (gris).</summary>
    public static void Heart(Rect r, bool full)
    {
        Color old = GUI.color;
        GUI.color = full ? Red : new Color(0.25f, 0.25f, 0.28f, 0.9f);
        GUI.DrawTexture(r, texHeart);
        GUI.color = old;
    }

    /// <summary>Estrella dorada (ganada) o gris (no ganada).</summary>
    public static void Star(Rect r, bool earned)
    {
        Color old = GUI.color;
        GUI.color = earned ? Gold : new Color(0.3f, 0.3f, 0.33f, 0.9f);
        GUI.DrawTexture(r, texStar);
        GUI.color = old;
    }

    /// <summary>Icono de pescado dorado (cuerpo + cola + ojo).</summary>
    public static void Fish(Rect r)
    {
        Circle(new Rect(r.x + r.width * 0.25f, r.y, r.width * 0.75f, r.height), Gold);
        Color old = GUI.color;
        GUI.color = Gold;
        GUIUtility.RotateAroundPivot(45f, new Vector2(r.x + r.width * 0.2f, r.y + r.height * 0.5f));
        GUI.DrawTexture(new Rect(r.x + r.width * 0.2f - r.height * 0.28f, r.y + r.height * 0.5f - r.height * 0.28f,
                                 r.height * 0.56f, r.height * 0.56f), texWhite);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Scale, Scale, 1f));
        GUI.color = old;
        Circle(new Rect(r.x + r.width * 0.78f, r.y + r.height * 0.3f, r.height * 0.2f, r.height * 0.2f), new Color(0.1f, 0.08f, 0.1f));
    }

    /// <summary>Círculo de color (monedas, iconos).</summary>
    public static void Circle(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, texCircle);
        GUI.color = old;
    }

    /// <summary>Texto con tamaño, color y alineación libres (con sombra).</summary>
    public static void Text(Rect r, string text, int size, Color color,
                            TextAnchor anchor = TextAnchor.MiddleCenter, bool bold = true)
    {
        label.fontSize = size;
        label.alignment = anchor;
        label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;

        label.normal.textColor = new Color(0f, 0f, 0f, 0.65f * color.a);
        GUI.Label(new Rect(r.x + 3, r.y + 3, r.width, r.height), text, label);
        label.normal.textColor = color;
        GUI.Label(r, text, label);
    }

    // Textura de corazón hecha por código con la fórmula (x² + y² - 1)³ - x²·y³ <= 0
    private static Texture2D MakeHeartTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int py = 0; py < size; py++)
        for (int px = 0; px < size; px++)
        {
            float x = (px / (float)(size - 1) - 0.5f) * 2.6f;
            float y = (py / (float)(size - 1) - 0.45f) * 2.6f;
            float a = x * x + y * y - 1f;
            bool inside = a * a * a - x * x * y * y * y <= 0f;
            tex.SetPixel(px, py, inside ? Color.white : new Color(1f, 1f, 1f, 0f));
        }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        return tex;
    }

    // Estrella de 5 puntas: el borde va de radio "exterior" (puntas) a "interior" (huecos)
    private static Texture2D MakeStarTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) / 2f;
        float outer = c * 0.98f, inner = outer * 0.45f;
        float seg = Mathf.PI / 5f; // 36°
        for (int py = 0; py < size; py++)
        for (int px = 0; px < size; px++)
        {
            float dx = px - c, dy = py - c;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float a = Mathf.Atan2(dx, dy); // 0 = arriba
            if (a < 0f) a += Mathf.PI * 2f;
            float k = (a % (seg * 2f)) / seg;            // 0..2
            float f = k <= 1f ? k : 2f - k;               // 0 en la punta, 1 en el hueco
            // Interpolación entre punta y hueco a lo largo del lado (aprox. recta)
            float edge = 1f / ((1f - f) / outer + f / inner);
            float alpha = Mathf.Clamp01(edge - d + 0.5f);
            tex.SetPixel(px, py, new Color(1f, 1f, 1f, alpha));
        }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        return tex;
    }

    private static Texture2D MakeCircleTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = (size - 1) / 2f;
        for (int py = 0; py < size; py++)
        for (int px = 0; px < size; px++)
        {
            float d = Mathf.Sqrt((px - c) * (px - c) + (py - c) * (py - c));
            float alpha = Mathf.Clamp01(c - d + 0.5f); // borde suave
            tex.SetPixel(px, py, new Color(1f, 1f, 1f, alpha));
        }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        return tex;
    }

    public static void Hud(Rect r, string text)
    {
        GUI.DrawTexture(r, texHud);
        GUI.Label(r, text, hud);
    }

    public static void Alert(Rect r, string text)
    {
        GUI.DrawTexture(r, texHud);
        GUI.Label(r, text, alert);
    }

    // ---------------- Creación de estilos ----------------

    public static Texture2D MakeTexture(Color color)
    {
        var tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave; // que no se borre al cambiar de escena
        return tex;
    }

    private static void CreateStyles()
    {
        // Si la textura se destruyó (por ejemplo al recompilar), los recreamos
        if (button != null && texButton != null && texHeart != null && texStar != null && label != null) return;

        texWhite  = MakeTexture(Color.white);
        texHeart  = MakeHeartTexture(64);
        texCircle = MakeCircleTexture(64);
        texStar   = MakeStarTexture(96);

        texDim          = MakeTexture(new Color(0f, 0f, 0f, 0.55f));
        texPanel        = MakeTexture(new Color(0.08f, 0.09f, 0.12f, 0.92f));
        texButton       = MakeTexture(new Color(0.16f, 0.55f, 0.24f, 1f));
        texButtonHover  = MakeTexture(new Color(0.22f, 0.72f, 0.32f, 1f));
        texButtonActive = MakeTexture(new Color(0.12f, 0.40f, 0.18f, 1f));
        texHud          = MakeTexture(new Color(0f, 0f, 0f, 0.45f));

        title = new GUIStyle(GUI.skin.label)
        {
            fontSize = 96, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter
        };

        subtitle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 34, alignment = TextAnchor.MiddleCenter, wordWrap = true
        };
        subtitle.normal.textColor = new Color(0.9f, 0.9f, 0.9f);

        body = new GUIStyle(GUI.skin.label)
        {
            fontSize = 30, alignment = TextAnchor.UpperLeft, wordWrap = true, richText = true
        };
        body.normal.textColor = Color.white;

        button = new GUIStyle(GUI.skin.button)
        {
            fontSize = 40, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter
        };
        button.normal.background = texButton;
        button.hover.background = texButtonHover;
        button.active.background = texButtonActive;
        button.focused.background = texButton;
        button.normal.textColor = button.hover.textColor = button.active.textColor = button.focused.textColor = Color.white;

        hud = new GUIStyle(GUI.skin.label)
        {
            fontSize = 32, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter
        };
        hud.normal.textColor = Color.white;

        alert = new GUIStyle(hud);
        alert.normal.textColor = Red;

        label = new GUIStyle(GUI.skin.label) { richText = true, wordWrap = false };
    }
}
