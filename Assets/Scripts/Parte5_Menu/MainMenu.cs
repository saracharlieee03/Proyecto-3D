using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// PARTE 5 - Menú principal (escena "MenuPrincipal").
/// Botones: Jugar, Dificultad, Instrucciones, Créditos y Salir. Muestra el récord.
/// La escena del juego tiene que estar en File > Build Profiles (el constructor ya la agrega).
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameScene = "JuegoCurso";
    [SerializeField] private string gameTitle = "GATITO VALIENTE";

    [Header("Créditos (cámbialos por los de tu equipo)")]
    [SerializeField] private string[] teamMembers = { "Integrante 1", "Integrante 2", "Integrante 3" };
    [SerializeField] private string course = "Desarrollo de Videojuegos 3D";
    [SerializeField] private string teacher = "Docente del curso";
    [SerializeField] private string year = "2026";

    private enum MenuScreen { Main, Instructions, Credits }
    private MenuScreen screen = MenuScreen.Main;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Play()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameScene);
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // en el editor: detener Play
#else
        Application.Quit();                              // en el juego compilado: cerrar
#endif
    }

    private void OnGUI()
    {
        MenuUI.Begin();
        float w = MenuUI.VirtualWidth;
        float cx = w / 2f;

        MenuUI.DimScreen();

        switch (screen)
        {
            case MenuScreen.Instructions: DrawInstructions(cx); return;
            case MenuScreen.Credits:      DrawCredits(cx);      return;
        }

        // Título que "flota" suavemente
        float wobble = Mathf.Sin(Time.unscaledTime * 2f) * 6f;
        MenuUI.Title(new Rect(0, 100 + wobble, w, 140), gameTitle, new Color(1f, 0.62f, 0.28f));
        MenuUI.Subtitle(new Rect(cx - 550, 245, 1100, 60), "Recoge los pescados dorados, esquiva las trampas y escapa de los perritos");
        MenuUI.Text(new Rect(0, 305, w, 50), "RÉCORD: " + GameData.Record, 34, MenuUI.Gold);

        float bw = 460f, bh = 82f, y = 380f, gap = 102f;
        float bx = cx - bw / 2f;
        if (MenuUI.Button(new Rect(bx, y, bw, bh), "JUGAR")) Play();
        if (MenuUI.Button(new Rect(bx, y + gap, bw, bh), "DIFICULTAD: " + GameData.DifficultyName))
            GameData.Difficulty = (GameData.Difficulty + 1) % 3; // Fácil -> Normal -> Difícil -> Fácil
        if (MenuUI.Button(new Rect(bx, y + gap * 2, bw, bh), "INSTRUCCIONES")) screen = MenuScreen.Instructions;
        if (MenuUI.Button(new Rect(bx, y + gap * 3, bw, bh), "CRÉDITOS"))      screen = MenuScreen.Credits;
        if (MenuUI.Button(new Rect(bx, y + gap * 4, bw, bh), "SALIR"))         Quit();

        MenuUI.Text(new Rect(0, 1000, w, 40), "M: activar / silenciar música", 24, new Color(0.8f, 0.8f, 0.8f),
                    TextAnchor.MiddleCenter, false);
    }

    private void DrawInstructions(float cx)
    {
        Rect panel = new Rect(cx - 600, 60, 1200, 960);
        MenuUI.Panel(panel);
        MenuUI.Title(new Rect(panel.x, panel.y + 15, panel.width, 110), "INSTRUCCIONES", MenuUI.Green);

        MenuUI.Body(new Rect(panel.x + 70, panel.y + 140, panel.width - 140, 700),
            "<b>Controles</b>\n" +
            "  • <b>WASD</b> o <b>flechas</b>: moverte      • <b>Shift</b>: correr (gasta energía)\n" +
            "  • <b>Espacio</b>: saltar      • <b>Esc</b>: pausa      • <b>M</b>: música\n\n" +
            "<b>Objetivo</b>\n" +
            "  • Eres un <color=#ff9e47><b>gatito</b></color>. Recoge todos los <color=#ffd126><b>pescados dorados</b></color> antes de que acabe el tiempo.\n" +
            "  • Los <b>perritos</b> te persiguen (sale un <color=#f03333><b>!</b></color> cuando te ven). No saltan: súbete a las <b>cajas</b>.\n" +
            "  • Pescados seguidos = <color=#ff73d9><b>COMBO</b></color> (x2, x3... x5). Termina rápido para ganar <color=#ffd126><b>3 estrellas</b></color>.\n" +
            "  • 3 niveles: día, atardecer y noche. Cada uno con más perritos y nuevas trampas.\n\n" +
            "<b>Power-ups</b>\n" +
            "  • <color=#f03333><b>Corazón</b></color>: +1 vida      • <color=#7ad957><b>Hierba gatera</b></color>: super velocidad\n" +
            "  • <color=#59b3ff><b>Cubito de hielo</b></color>: congela a los perritos 5 segundos\n\n" +
            "<b>Trampas</b>\n" +
            "  • <b>Aspas giratorias</b> (nivel 2): ¡sáltalas!   • <b>Pinchos</b> (nivel 3): pasa cuando se esconden.\n" +
            "  • Usa el <b>ascensor</b> azul para subir al <b>rascador gigante</b>: ¡arriba hay premios!");

        if (MenuUI.Button(new Rect(cx - 210, panel.yMax - 120, 420, 90), "VOLVER"))
            screen = MenuScreen.Main;
    }

    private void DrawCredits(float cx)
    {
        Rect panel = new Rect(cx - 520, 110, 1040, 860);
        MenuUI.Panel(panel);
        MenuUI.Title(new Rect(panel.x, panel.y + 20, panel.width, 110), "CRÉDITOS", MenuUI.Gold);

        MenuUI.Text(new Rect(panel.x, panel.y + 150, panel.width, 50), "Desarrollado por", 32, MenuUI.Green);
        float yy = panel.y + 205;
        foreach (string member in teamMembers)
        {
            MenuUI.Text(new Rect(panel.x, yy, panel.width, 46), member, 34, Color.white, TextAnchor.MiddleCenter, false);
            yy += 48;
        }

        yy += 30;
        MenuUI.Text(new Rect(panel.x, yy, panel.width, 44), course, 30, MenuUI.Gold);
        MenuUI.Text(new Rect(panel.x, yy + 48, panel.width, 44), teacher + "  ·  " + year, 28, Color.white,
                    TextAnchor.MiddleCenter, false);
        MenuUI.Text(new Rect(panel.x, yy + 110, panel.width, 40), "Hecho en Unity · Música y efectos de sonido del curso", 24,
                    new Color(0.8f, 0.8f, 0.8f), TextAnchor.MiddleCenter, false);

        if (MenuUI.Button(new Rect(cx - 210, panel.yMax - 130, 420, 90), "VOLVER"))
            screen = MenuScreen.Main;
    }
}
