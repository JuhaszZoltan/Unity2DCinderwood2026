using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Szünet: a Pause akcióra megállítja, majd újra elindítja a játék óráját (Time.timeScale).
/// Szünet alatt a Player akciócsoport ki van kapcsolva, hogy a hős ne reagáljon a billentyűkre;
/// maga a Pause akció bekapcsolva marad, különben nem lehetne folytatni.
/// Jelenetenként egy GameObjectre való (GameManager).
/// </summary>
public class PauseController : MonoBehaviour
{
    private InputActionMap _playerMap;
    private InputAction _pauseAction;
    private bool _isPaused;

    public bool IsPaused => _isPaused;

    private void Awake()
    {
        _playerMap = InputSystem.actions.FindActionMap("Player");
        _pauseAction = InputSystem.actions.FindAction("Pause");
    }

    private void Update()
    {
        if (_pauseAction.WasPressedThisFrame())
        {
            SetPaused(!_isPaused);
        }
    }

    public void SetPaused(bool isPaused)
    {
        _isPaused = isPaused;

        if (_isPaused)
        {
            // 0-s időskálánál a fizika és az animáció áll, a Time.deltaTime értéke 0.
            Time.timeScale = 0f;
            _playerMap.Disable();
            _pauseAction.Enable();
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
