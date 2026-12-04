using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// PARTE 5 - Menú dentro del juego (escena "JuegoCurso").
///  - Esc (o Start en el mando): pausa con Continuar / Reiniciar / Música / Menú principal.
///  - Cuando el jugador pierde: pantalla de GAME OVER con el motivo, puntos y récord.
///  - MEJORA: pantalla de VICTORIA al terminar todos los niveles.
///  - Avisa en pantalla cuando el enemigo te está persiguiendo.
///
/// Pausar = Time.timeScale = 0 (la física y el tiempo se detienen).
/// </summary>
public class GameMenu : MonoBehaviour
{
    public static GameMenu Instance { get; private set; }

    [SerializeField] private string menuScene = "MenuPrincipal";

    private enum MenuState { Playing, Paused, GameOver, Victory }
    private MenuState state = MenuState.Playing;

    private float hintTimer = 8f; // muestra los controles los primeros segundos
    private string gameOverReason = "¡Te atrapó!";
    private bool newRecord;
    private float timeScaleBeforePause = 1f;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (hintTimer > 0f) hintTimer -= Time.unscaledDeltaTime;

        bool pausePressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (pausePressed)
        {
            if (state == MenuState.Playing) Pause();
            else if (state == MenuState.Paused) Resume();
        }

        // Atajo: R para reintentar en las pantallas finales
        if ((state == MenuState.GameOver || state == MenuState.Victory) &&
            Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Restart();
    }

    public void Pause()
    {
        // No se puede pausar durante la cuenta atrás o al pasar de nivel
        if (LevelManager.Instance != null && !LevelManager.Instance.CanPause) return;

        state = MenuState.Paused;
        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        state = MenuState.Playing;
        Time.timeScale = timeScaleBeforePause > 0f ? timeScaleBeforePause : 1f;
    }

    public void ShowGameOver()
    {
        ShowGameOver("¡Te atrapó!");
    }

    public void ShowGameOver(string reason)
    {
        if (state == MenuState.GameOver || state == MenuState.Victory) return;
        state = MenuState.GameOver;
        gameOverReason = string.IsNullOrEmpty(reason) ? "¡Te atrapó!" : reason;
        Time.timeScale = 0f;
        SaveRecord();
        AudioManager.PlayStatic(AudioManager.Sfx.GameOver);
    }

    public void ShowVictory()
    {
        if (state == MenuState.GameOver || state == MenuState.Victory) return;
        state = MenuState.Victory;
        Time.timeScale = 0f;
        SaveRecord();
        AudioManager.PlayStatic(AudioManager.Sfx.Victory);
    }

    private void SaveRecord()
    {
        if (LevelManager.Instance != null)
            newRecord = GameData.TrySetRecord(LevelManager.Instance.Score);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    private bool AnyEnemyChasing()
    {
        foreach (var e in EnemyStateMachine.All)
            if (e != null && !e.IsFrozen && e.CurrentState != EnemyStateMachine.EnemyState.Patrol) return true;
        return false;
    }

    private void OnGUI()
    {
        GUI.depth = -10; // por encima del HUD
        MenuUI.Begin();
        float w = MenuUI.VirtualWidth;
        float cx = w / 2f;

        if (state == MenuState.Playing)
        {
            bool playing = LevelManager.Instance == null || LevelManager.Instance.CurrentPhase == LevelManager.Phase.Playing;
            if (playing && AnyEnemyChasing())
                MenuUI.Alert(new Rect(cx - 260, 160, 520, 60), "¡UN PERRITO TE PERSIGUE!");

            if (hintTimer > 0f)
                MenuUI.Hud(new Rect(cx - 560, 940, 1120, 60),
                    "WASD: moverte  ·  Espacio: saltar  ·  Shift: correr  ·  Esc: pausa  ·  M: música");
            return;
        }

        MenuUI.DimScreen();
        float bw = 440f, bh = 90f, bx = cx - bw / 2f;
        int score = LevelManager.Instance != null ? LevelManager.Instance.Score : 0;

        if (state == MenuState.Paused)
        {
            Rect panel = new Rect(cx - 330, 170, 660, 740);
            MenuUI.Panel(panel);
            MenuUI.Title(new Rect(panel.x, panel.y + 25, panel.width, 120), "PAUSA", MenuUI.Green);
            if (MenuUI.Button(new Rect(bx, panel.y + 180, bw, bh), "CONTINUAR"))      Resume();
            if (MenuUI.Button(new Rect(bx, panel.y + 290, bw, bh), "REINICIAR"))      Restart();
            bool muted = AudioManager.Instance != null && AudioManager.Instance.MusicMuted;
            if (MenuUI.Button(new Rect(bx, panel.y + 400, bw, bh), muted ? "MÚSICA: NO" : "MÚSICA: SÍ"))
                if (AudioManager.Instance != null) AudioManager.Instance.ToggleMusic();
            if (MenuUI.Button(new Rect(bx, panel.y + 510, bw, bh), "MENÚ PRINCIPAL")) GoToMainMenu();
            MenuUI.Text(new Rect(panel.x, panel.y + 630, panel.width, 50),
                "Puntos: " + score + "   ·   Dificultad: " + GameData.DifficultyName, 28, Color.white, TextAnchor.MiddleCenter, false);
            return;
        }

        Rect end = new Rect(cx - 380, 150, 760, 780);
        MenuUI.Panel(end);

        if (state == MenuState.GameOver)
        {
            MenuUI.Title(new Rect(end.x, end.y + 25, end.width, 120), "GAME OVER", MenuUI.Red);
            MenuUI.Subtitle(new Rect(end.x, end.y + 150, end.width, 60), gameOverReason);
        }
        else
        {
            MenuUI.Title(new Rect(end.x, end.y + 25, end.width, 120), "¡VICTORIA!", MenuUI.Gold);
            MenuUI.Subtitle(new Rect(end.x, end.y + 140, end.width, 60), "¡El gatito escapó de todos los perritos!");
            if (LevelManager.Instance != null)
            {
                int stars = LevelManager.Instance.TotalStars, max = LevelManager.Instance.MaxStars;
                MenuUI.Star(new Rect(end.x + end.width / 2f - 130, end.y + 192, 40, 40), true);
                MenuUI.Text(new Rect(end.x + end.width / 2f - 80, end.y + 190, 260, 44), "Estrellas: " + stars + " / " + max, 30,
                            MenuUI.Gold, TextAnchor.MiddleLeft);
            }
        }

        MenuUI.Text(new Rect(end.x, end.y + 235, end.width, 70), "PUNTOS: " + score, 54, MenuUI.Gold);
        if (newRecord)
            MenuUI.Text(new Rect(end.x, end.y + 295, end.width, 50), "¡NUEVO RÉCORD!", 40, MenuUI.Green);
        else
            MenuUI.Text(new Rect(end.x, end.y + 295, end.width, 50), "Récord: " + GameData.Record, 32, Color.white,
                        TextAnchor.MiddleCenter, false);

        string again = state == MenuState.Victory ? "JUGAR DE NUEVO" : "REINTENTAR (R)";
        if (MenuUI.Button(new Rect(bx, end.y + 400, bw, bh), again))          Restart();
        if (MenuUI.Button(new Rect(bx, end.y + 510, bw, bh), "MENÚ PRINCIPAL")) GoToMainMenu();

        if (state == MenuState.GameOver)
            MenuUI.Text(new Rect(end.x, end.y + 640, end.width, 50), "Consejo: los perritos no saltan. ¡Súbete a las cajas!", 26,
                        new Color(0.85f, 0.85f, 0.85f), TextAnchor.MiddleCenter, false);
    }
}
