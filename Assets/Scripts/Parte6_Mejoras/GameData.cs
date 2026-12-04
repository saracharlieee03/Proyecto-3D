using UnityEngine;

/// <summary>
/// MEJORA - Datos que se guardan entre partidas con PlayerPrefs:
///  - Récord (mejor puntuación).
///  - Dificultad elegida en el menú (Fácil / Normal / Difícil).
/// Es una clase "static": no va en ningún objeto, se usa desde cualquier script.
/// </summary>
public static class GameData
{
    private const string KeyRecord = "Record";
    private const string KeyDifficulty = "Dificultad";

    public static readonly string[] DifficultyNames = { "FÁCIL", "NORMAL", "DIFÍCIL" };

    /// <summary>0 = Fácil, 1 = Normal, 2 = Difícil</summary>
    public static int Difficulty
    {
        get => PlayerPrefs.GetInt(KeyDifficulty, 1);
        set
        {
            PlayerPrefs.SetInt(KeyDifficulty, Mathf.Clamp(value, 0, 2));
            PlayerPrefs.Save();
        }
    }

    public static string DifficultyName => DifficultyNames[Mathf.Clamp(Difficulty, 0, 2)];

    // Fácil: enemigos más lentos y más tiempo. Difícil: al revés.
    public static float EnemySpeedMultiplier => Difficulty == 0 ? 0.85f : (Difficulty == 2 ? 1.15f : 1f);
    public static float TimeMultiplier       => Difficulty == 0 ? 1.3f  : (Difficulty == 2 ? 0.8f  : 1f);

    public static int Record => PlayerPrefs.GetInt(KeyRecord, 0);

    /// <summary>Guarda la puntuación si supera el récord. Devuelve true si es nuevo récord.</summary>
    public static bool TrySetRecord(int score)
    {
        if (score <= Record) return false;
        PlayerPrefs.SetInt(KeyRecord, score);
        PlayerPrefs.Save();
        return true;
    }
}
