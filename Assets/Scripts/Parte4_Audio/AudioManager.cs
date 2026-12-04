using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// PARTE 4 - Administrador de audio global (patrón Singleton).
/// - Reproduce la música de fondo en bucle.
/// - Ofrece PlaySFX() para sonidos 2D desde cualquier script:
///       AudioManager.Instance.PlaySFX(miClip);
/// - Sobrevive al cambiar de escena, así la música no se corta.
///
/// MEJORAS:
/// - Efectos del juego con nombre: AudioManager.Instance.Play(AudioManager.Sfx.Coin);
///   (clic de botones, moneda, power-up, nivel, victoria, game over, cuenta atrás).
/// - Tecla M: silenciar / activar la música. También desde el menú de pausa.
/// </summary>
public class AudioManager : MonoBehaviour
{
    // Singleton: una única instancia accesible desde cualquier lugar
    public static AudioManager Instance { get; private set; }

    public enum Sfx { Click, Coin, PowerUp, LevelUp, Victory, GameOver, Beep }

    [Header("Música")]
    [SerializeField] private AudioClip backgroundMusic;
    [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.4f;

    [Header("Efectos de sonido")]
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 1f;

    [Header("MEJORA: efectos del juego")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip powerUpSound;
    [SerializeField] private AudioClip levelUpSound;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip beepSound;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private bool musicMuted;

    public bool MusicMuted => musicMuted;

    private void Awake()
    {
        // Si ya existe un AudioManager (por ejemplo al recargar la escena), destruimos este duplicado
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Creamos dos AudioSource por código: uno para música y otro para efectos
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = musicVolume;
        musicSource.ignoreListenerPause = true;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.ignoreListenerPause = true;

        if (backgroundMusic != null)
            PlayMusic(backgroundMusic);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame)
            ToggleMusic();
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, sfxVolume);
    }

    /// <summary>Reproduce un efecto del juego por su nombre.</summary>
    public void Play(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.Click:    PlaySFX(clickSound);    break;
            case Sfx.Coin:     PlaySFX(coinSound);     break;
            case Sfx.PowerUp:  PlaySFX(powerUpSound);  break;
            case Sfx.LevelUp:  PlaySFX(levelUpSound);  break;
            case Sfx.Victory:  PlaySFX(victorySound);  break;
            case Sfx.GameOver: PlaySFX(gameOverSound); break;
            case Sfx.Beep:     PlaySFX(beepSound);     break;
        }
    }

    /// <summary>Atajo que no falla si no hay AudioManager en la escena.</summary>
    public static void PlayStatic(Sfx sfx)
    {
        if (Instance != null) Instance.Play(sfx);
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (!musicMuted) musicSource.volume = musicVolume;
    }

    public void ToggleMusic()
    {
        musicMuted = !musicMuted;
        musicSource.volume = musicMuted ? 0f : musicVolume;
    }
}
