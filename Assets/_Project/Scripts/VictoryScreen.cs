using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// A győzelem képernyője: kiírja a munkamenet adatait (játékidő, érmék), és visszavisz a főmenübe.
/// A Victory jelenet vásznára való.
/// </summary>
public class VictoryScreen : MonoBehaviour
{
    [Tooltip("A játékidőt kiíró szöveg.")]
    [SerializeField] private TMP_Text _timeLabel;

    [Tooltip("Az érmék számát kiíró szöveg.")]
    [SerializeField] private TMP_Text _coinsLabel;

    [Tooltip("Ez a gomb kapja a kijelölést (Main Menu).")]
    [SerializeField] private Button _firstButton;

    [Tooltip("A főmenü jelenetének neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _menuScene = "MainMenu";

    private void Start()
    {
        int totalSeconds = Mathf.FloorToInt(GameSession.PlayTime);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        // A :00 formátum két számjegyre egészít ki: 3 perc 7 másodperc így 03:07.
        _timeLabel.text = $"Time  {minutes:00}:{seconds:00}";
        _coinsLabel.text = $"Coins  {GameSession.Coins}";

        _firstButton.Select();
    }

    /// <summary>A Main Menu gomb hívja.</summary>
    public void QuitToMenu()
    {
        SceneManager.LoadScene(_menuScene);
    }
}
