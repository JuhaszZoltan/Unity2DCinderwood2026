using UnityEngine;

/// <summary>
/// Egy nehézségi szint adatlapja: a neve, amit a játékos lát, és három szorzó.
/// A szorzók alapértéke 1: egy frissen létrehozott adatlap a normál játékot írja le.
/// </summary>
[CreateAssetMenu(fileName = "NewDifficulty", menuName = "Cinderwood/Difficulty")]
public class DifficultyData : ScriptableObject
{
    [Tooltip("Állandó azonosító: a mentett játék ezzel hivatkozik a szintre. Soha ne írd át.")]
    [SerializeField] private string _id = "";

    [Tooltip("A szint neve, ahogy a játékos látja.")]
    [SerializeField] private string _displayName = "Normal";

    [Tooltip("Egy mondat: mit választ, aki ezt választja.")]
    [TextArea(2, 3)]
    [SerializeField] private string _description = "";

    [Header("Szorzók")]
    [Tooltip("A hős legnagyobb életerejének szorzója: hány hibát bír el.")]
    [SerializeField] private float _healthScale = 1f;

    [Tooltip("Az ellenségek szüneteinek szorzója: mennyi ideje van a játékosnak két támadás között.")]
    [SerializeField] private float _restScale = 1f;

    [Tooltip("A véletlen zsákmány esélyének szorzója: milyen gyakran jön segítség.")]
    [SerializeField] private float _lootScale = 1f;

    public string Id => _id;
    public string DisplayName => _displayName;
    public string Description => _description;
    public float HealthScale => _healthScale;
    public float RestScale => _restScale;

    /// <summary>
    /// Egy véletlen jutalom esélye ezen a szinten. Ami mindig jár (1-es esély: az érme, a repülő szem töltete),
    /// ahhoz a nehézség nem nyúl: csak a szerencse változik.
    /// </summary>
    public float ScaleChance(float chance)
    {
        if (chance >= 1f)
        {
            return chance;
        }

        return chance * _lootScale;
    }
}
