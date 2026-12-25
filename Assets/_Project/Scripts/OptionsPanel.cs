using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A beállítások panelje. A sorok (hangerők, billentyűk) magukról gondoskodnak; a panel azt tudja, ami közös:
/// kié az első kijelölés, vár-e valamelyik sor billentyűre, és mikor kell a mentést a gépre kiírni.
/// Az OptionsPanel prefab gyökerére való; a főmenü és a szünet is ezt a prefabot mutatja.
/// </summary>
public class OptionsPanel : MonoBehaviour
{
    [Tooltip("Megnyitáskor ez kapja a kijelölést (az első csúszka).")]
    [SerializeField] private Selectable _firstSelected;

    [Tooltip("A teljes képernyő kapcsolója.")]
    [SerializeField] private Toggle _fullscreenToggle;

    [Tooltip("A képernyőrázkódás kapcsolója.")]
    [SerializeField] private Toggle _shakeToggle;

    [Tooltip("Üzenet a játékosnak: billentyűre várunk, vagy a billentyű már foglalt.")]
    [SerializeField] private TMP_Text _messageLabel;

    [Tooltip("A billentyűsorok; visszaállítás után mindegyik újra kiírja a billentyűjét.")]
    [SerializeField] private RebindButton[] _rebindButtons;

    private bool _isListening;

    /// <summary>Vár-e éppen billentyűre valamelyik sor.</summary>
    public bool IsListening => _isListening;

    // A PlayerPrefs a memóriában gyűjti a változásokat; a panel bezárásakor írjuk ki őket a gépre.
    private void OnDisable()
    {
        PlayerPrefs.Save();
    }

    // Telefonon a játékot ki lehet söpörni a futók közül: a háttérbe kerülés az utolsó biztos alkalom a mentésre.
    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused)
        {
            PlayerPrefs.Save();
        }
    }

    /// <summary>A panel gazdája hívja (MainMenu, GameFlow), miután bekapcsolta.</summary>
    public void Open()
    {
        _fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
        _shakeToggle.SetIsOnWithoutNotify(GameSettings.IsShakeEnabled);
        _messageLabel.text = "";
        _firstSelected.Select();
    }

    /// <summary>A kapcsoló On Value Changed eseménye hívja. Ezt a beállítást a Unity magától megjegyzi.</summary>
    public void ChangeFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    /// <summary>A rázkódás kapcsolójának On Value Changed eseménye hívja.</summary>
    public void ChangeShake(bool isEnabled)
    {
        GameSettings.SetShake(isEnabled);
    }

    /// <summary>A Reset Keys gomb hívja.</summary>
    public void ResetKeys()
    {
        if (_isListening)
        {
            return;
        }

        GameSettings.ResetBindings();

        foreach (RebindButton button in _rebindButtons)
        {
            button.ShowKey();
        }

        _messageLabel.text = "The keys are back to the original.";
    }

    /// <summary>A billentyűsorok hívják, amikor várni kezdenek.</summary>
    public void BeginListening()
    {
        _isListening = true;
        _messageLabel.text = "Press a key, or Esc to cancel.";
    }

    /// <summary>A billentyűsorok hívják, amikor a várakozás véget ért; az üzenet lehet üres is.</summary>
    public void EndListening(string message)
    {
        _isListening = false;
        _messageLabel.text = message;
    }
}
