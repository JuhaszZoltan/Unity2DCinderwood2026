using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// A főmenü: új játékot indít, megmutatja a beállításokat és a közreműködők listáját, és kilép a játékból.
/// A gombok a Play, a ShowOptions, a ShowCredits, a ShowMain és a Quit metódust hívják.
/// A MainMenu jelenet vásznára való.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [Tooltip("Az első pálya jelenetének neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _firstLevel = "Level01";

    [Tooltip("A főmenü gombjait tartó panel.")]
    [SerializeField] private GameObject _mainPanel;

    [Tooltip("A beállítások panelje (az OptionsPanel objektum OptionsPanel componente).")]
    [SerializeField] private OptionsPanel _optionsPanel;

    [Tooltip("A közreműködők listáját tartó panel.")]
    [SerializeField] private GameObject _creditsPanel;

    [Tooltip("A főpanelen ez a gomb kapja a kijelölést (Play).")]
    [SerializeField] private Button _firstButton;

    [Tooltip("A Credits panelen ez a gomb kapja a kijelölést (Back).")]
    [SerializeField] private Button _creditsBackButton;

    [Tooltip("A Quit gomb: a böngészőben futó játékból nem lehet kilépni, ott elrejtjük.")]
    [SerializeField] private GameObject _quitButton;

    private InputAction _cancelAction;

    private void Awake()
    {
        _cancelAction = InputSystem.actions.FindAction("UI/Cancel");
    }

    private void Start()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            _quitButton.SetActive(false);
        }

        ShowMain();
    }

    private void Update()
    {
        if (!_cancelAction.WasPressedThisFrame())
        {
            return;
        }

        // A Cancel akció (Esc, a kontrolleren a jobb oldali gomb) az alpanelekről visszavisz a főpanelre.
        if (_creditsPanel.activeSelf || _optionsPanel.gameObject.activeSelf)
        {
            ShowMain();
        }
    }

    /// <summary>A Play gomb hívja: tiszta lappal indítja az első pályát.</summary>
    public void Play()
    {
        GameSession.Clear();
        SceneManager.LoadScene(_firstLevel);
    }

    /// <summary>Az Options gomb hívja.</summary>
    public void ShowOptions()
    {
        _mainPanel.SetActive(false);
        _optionsPanel.gameObject.SetActive(true);
        _optionsPanel.Open();
    }

    /// <summary>A Credits gomb hívja.</summary>
    public void ShowCredits()
    {
        _mainPanel.SetActive(false);
        _creditsPanel.SetActive(true);
        _creditsBackButton.Select();
    }

    /// <summary>Az alpanelek Back gombja hívja; induláskor is ez állítja be a paneleket.</summary>
    public void ShowMain()
    {
        _optionsPanel.gameObject.SetActive(false);
        _creditsPanel.SetActive(false);
        _mainPanel.SetActive(true);
        _firstButton.Select();
    }

    /// <summary>A Quit gomb hívja. A szerkesztőben nem történik semmi: csak a kész játék tud kilépni.</summary>
    public void Quit()
    {
        Application.Quit();
    }
}
