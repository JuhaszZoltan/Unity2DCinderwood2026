using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Szünet: a Pause akcióra megállítja, majd újra elindítja a játék óráját (Time.timeScale),
/// és megmutatja, illetve elrejti a szünet paneljét. A panel gombjai a Resume és a RestartLevel metódust hívják.
/// Szünet alatt a Player akciócsoport ki van kapcsolva, hogy a hős ne reagáljon a billentyűkre;
/// maga a Pause akció bekapcsolva marad, különben nem lehetne folytatni.
/// Jelenetenként egy GameObjectre való (GameManager).
/// </summary>
public class PauseController : MonoBehaviour
{
    [Tooltip("A szünet panelje a HUD-on; csak szünet alatt látszik.")]
    [SerializeField] private GameObject _pausePanel;

    [Tooltip("Szünetkor ez a gomb kapja a kijelölést, hogy a panel billentyűzettel és kontrollerrel is kezelhető legyen.")]
    [SerializeField] private Button _firstButton;

    private InputActionMap _playerMap;
    private InputAction _pauseAction;
    private bool _isPaused;

    public bool IsPaused => _isPaused;

    private void Awake()
    {
        _playerMap = InputSystem.actions.FindActionMap("Player");
        _pauseAction = InputSystem.actions.FindAction("Pause");
    }

    private void Start()
    {
        _pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (_pauseAction.WasPressedThisFrame())
        {
            SetPaused(!_isPaused);
        }
    }

    /// <summary>A panel Resume gombja hívja: folytatja a játékot.</summary>
    public void Resume()
    {
        SetPaused(false);
    }

    /// <summary>A panel Restart gombja hívja: újratölti a jelenetet.</summary>
    public void RestartLevel()
    {
        // Az időt és az akciókat nem itt állítjuk vissza: újratöltéskor ez az objektum megszűnik,
        // és az OnDestroy elvégzi.
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void SetPaused(bool isPaused)
    {
        _isPaused = isPaused;
        _pausePanel.SetActive(_isPaused);

        if (_isPaused)
        {
            // 0-s időskálánál a fizika és az animáció áll, a Time.deltaTime értéke 0.
            Time.timeScale = 0f;
            _playerMap.Disable();
            _pauseAction.Enable();
            _firstButton.Select();
        }
        else
        {
            Time.timeScale = 1f;
            _playerMap.Enable();
        }
    }

    // Az időskála és az akciók állapota nem a jelenethez tartozik: jelenetváltáskor is megmarad.
    // Ha ez az objektum megszűnik (például újratöltjük a jelenetet), mindent visszaállítunk.
    private void OnDestroy()
    {
        Time.timeScale = 1f;
        _playerMap.Enable();
    }
}
