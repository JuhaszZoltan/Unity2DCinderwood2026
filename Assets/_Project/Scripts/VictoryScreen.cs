using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// A győzelem képernyője: kiírja a munkamenet adatait (játékidő, érmék, nehézség), és visszavisz a főmenübe.
/// A Victory jelenet vásznára való.
/// </summary>
public class VictoryScreen : MonoBehaviour
{
    [Tooltip("A játékidőt kiíró szöveg.")]
    [SerializeField] private TMP_Text _timeLabel;

    [Tooltip("Az érmék számát kiíró szöveg.")]
    [SerializeField] private TMP_Text _coinsLabel;

    [Tooltip("A nehézséget kiíró szöveg.")]
    [SerializeField] private TMP_Text _difficultyLabel;

    [Tooltip("Ez a gomb kapja a kijelölést (Main Menu).")]
    [SerializeField] private Button _firstButton;

    [Tooltip("A főmenü jelenetének neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _menuScene = "MainMenu";

    private void Start()
    {
        _timeLabel.text = $"Time  {GameSession.FormatTime(GameSession.PlayTime)}";
        _coinsLabel.text = $"Coins  {GameSession.Coins}";
        _difficultyLabel.text = $"Difficulty  {GameSession.Difficulty.DisplayName}";

        _firstButton.Select();
    }

    /// <summary>A Main Menu gomb hívja.</summary>
    public void QuitToMenu()
    {
        SceneManager.LoadScene(_menuScene);
    }
}
