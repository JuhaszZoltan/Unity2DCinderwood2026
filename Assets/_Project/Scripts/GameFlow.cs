using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>A játék lehetséges állapotai egy pályán.</summary>
public enum GameState
{
    Playing,
    Paused,
    GameOver,
    Inventory,
    Options,
    Dialogue
}

/// <summary>
/// A játék állapotának gazdája: egyedül ő állítja a játék óráját (Time.timeScale), ő kapcsolja a Player akciócsoportot,
/// és ő mutatja meg a szünet, a vereség, a táska, a beállítások és a párbeszéd paneljét.
/// A Pause akcióra szünetet tart, az Inventory akcióra kinyitja a táskát, a hős halála után megmutatja a vereség paneljét.
/// A panelek gombjai a Resume, a RestartLevel, a ShowOptions, a CloseOptions és a QuitToMenu metódust hívják.
/// A UI jelenet GameManager objektumára való; a hőst a PlayerBinder adja oda neki.
/// </summary>
public class GameFlow : MonoBehaviour, IPlayerBindable
{
    [Header("Szünet")]
    [Tooltip("A szünet panelje a HUD-on; csak szünet alatt látszik.")]
    [SerializeField] private GameObject _pausePanel;

    [Tooltip("Szünetkor ez a gomb kapja a kijelölést, hogy a panel billentyűzettel és kontrollerrel is kezelhető legyen.")]
    [SerializeField] private Button _firstButton;

    [Header("Vereség")]
    [Tooltip("A vereség panelje a HUD-on; csak a hős halála után látszik.")]
    [SerializeField] private GameObject _gameOverPanel;

    [Tooltip("A vereség paneljén ez a gomb kapja a kijelölést.")]
    [SerializeField] private Button _gameOverFirstButton;

    [Tooltip("Ennyi másodperc telik el a hős halála és a vereség panelje között (ennyi ideig látszik a halál mozdulata).")]
    [SerializeField] private float _gameOverDelay = 1f;

    [Header("Megállított pillanat")]
    [Tooltip("Amikor a hős megsérül, ennyi valódi másodpercre szinte megáll a játék.")]
    [SerializeField] private float _hurtStop = 0.08f;

    [Tooltip("Amikor a hős ütése talál, ennyi valódi másodpercre szinte megáll a játék.")]
    [SerializeField] private float _hitStop = 0.04f;

    [Header("Táska")]
    [Tooltip("A táska panelje a HUD-on (az InventoryPanel objektum InventoryPanel componente).")]
    [SerializeField] private InventoryPanel _inventoryPanel;

    [Header("Beállítások")]
    [Tooltip("A beállítások panelje a HUD-on (az OptionsPanel objektum OptionsPanel componente).")]
    [SerializeField] private OptionsPanel _optionsPanel;

    [Header("Párbeszéd")]
    [Tooltip("A párbeszéd panelje a HUD-on (a DialoguePanel objektum DialogueUI componente).")]
    [SerializeField] private DialogueUI _dialogue;

    [Header("Jelenetek")]
    [Tooltip("A főmenü jelenetének neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _menuScene = "MainMenu";

    [Header("Hangok")]
    [Tooltip("A felület hangjait megszólaltató AudioSource (a HUD vásznon van).")]
    [SerializeField] private AudioSource _uiSource;

    [Tooltip("A szünet bekapcsolásakor szól.")]
    [SerializeField] private AudioClip _pauseSound;

    [Tooltip("A játék folytatásakor szól.")]
    [SerializeField] private AudioClip _resumeSound;

    [Tooltip("A vereség paneljével együtt szól: rövid, lefelé lépő dallam.")]
    [SerializeField] private AudioClip _gameOverSound;

    // A megállított pillanatban ilyen gyorsan jár a játék órája. Nem nulla: az a szünet jele.
    private const float StopTimeScale = 0.05f;

    private InputActionMap _playerMap;
    private InputAction _pauseAction;
    private InputAction _inventoryAction;
    private Health _playerHealth;
    private PlayerTalk _playerTalk;
    private PlayerMelee _playerMelee;
    private Coroutine _stop;
    private GameState _state = GameState.Playing;

    public GameState State => _state;

    private void Awake()
    {
        _playerMap = InputSystem.actions.FindActionMap("Player");
        _pauseAction = InputSystem.actions.FindAction("Pause");
        _inventoryAction = InputSystem.actions.FindAction("Inventory");
    }

    public void Bind(GameObject player)
    {
        _playerHealth = player.GetComponent<Health>();
        _playerHealth.Died += PlayerHealth_Died;
        _playerHealth.Damaged += PlayerHealth_Damaged;

        // Nem minden hős harcol közelről: az íjászon nincs PlayerMelee, a mező nála üres marad.
        if (player.TryGetComponent(out _playerMelee))
        {
            _playerMelee.HitLanded += PlayerMelee_HitLanded;
        }

        _playerTalk = player.GetComponent<PlayerTalk>();
        _playerTalk.Started += PlayerTalk_Started;
        _dialogue.Finished += Dialogue_Finished;
    }

    private void Start()
    {
        _pausePanel.SetActive(false);
        _gameOverPanel.SetActive(false);
        _inventoryPanel.gameObject.SetActive(false);
        _optionsPanel.gameObject.SetActive(false);
        _dialogue.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_state == GameState.Playing)
        {
            // Szünet és vereség alatt a Time.deltaTime 0, de így a szándék is látszik: csak a játék ideje számít.
            GameSession.AddPlayTime(Time.deltaTime);
        }

        if (_pauseAction.WasPressedThisFrame())
        {
            if (_state == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
            else if (_state == GameState.Options)
            {
                CloseOptions();
            }
            else
            {
                Resume();
            }
        }
        else if (_inventoryAction.WasPressedThisFrame())
        {
            if (_state == GameState.Playing && !_playerHealth.IsDead)
            {
                SetState(GameState.Inventory);
            }
            else if (_state == GameState.Inventory)
            {
                Resume();
            }
        }
    }

    // A telefon a háttérbe tette a játékot (hívás, értesítés, képernyőzár): a játékost a szünet panelje várja.
    private void OnApplicationPause(bool isPaused)
    {
        if (isPaused && _state == GameState.Playing)
        {
            SetState(GameState.Paused);
        }
    }

    /// <summary>
    /// Bezárja a nyitott panelt, és folytatja a játékot. A szünetpanel Resume és a táskapanel Close gombja hívja,
    /// és így ér véget a beszélgetés is (az utolsó válasszal vagy az Esc billentyűvel).
    /// Vereség után nem csinál semmit: onnan csak a vereségpanel gombjai visznek tovább.
    /// </summary>
    public void Resume()
    {
        if (_state == GameState.Paused || _state == GameState.Inventory || _state == GameState.Dialogue)
        {
            SetState(GameState.Playing);
        }
    }

    /// <summary>A szünetpanel Options gombja hívja.</summary>
    public void ShowOptions()
    {
        SetState(GameState.Options);
    }

    /// <summary>A beállítások Back gombja hívja: vissza a szünethez.</summary>
    public void CloseOptions()
    {
        SetState(GameState.Paused);
    }

    /// <summary>A Restart és a Retry gomb hívja: újratölti a pályát.</summary>
    public void RestartLevel()
    {
        // Az időt és az akciókat nem itt állítjuk vissza: újratöltéskor ez az objektum megszűnik,
        // és az OnDestroy elvégzi.
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    /// <summary>A Main Menu gombok hívják: vissza a főmenübe.</summary>
    public void QuitToMenu()
    {
        SceneManager.LoadScene(_menuScene);
    }

    private void PlayerTalk_Started(Npc npc)
    {
        // Beszélgetni csak játék közben lehet, és csak élő hőssel.
        if (_state != GameState.Playing || _playerHealth.IsDead)
        {
            return;
        }

        SetState(GameState.Dialogue);
        _dialogue.Show(npc, _playerTalk.gameObject);
    }

    private void Dialogue_Finished()
    {
        Resume();
    }

    private void PlayerHealth_Damaged(Vector2 sourcePosition)
    {
        StopTime(_hurtStop);
    }

    private void PlayerMelee_HitLanded()
    {
        StopTime(_hitStop);
    }

    private void StopTime(float seconds)
    {
        // A nulla: kikapcsolva. A várakozás nulla másodpercnél is kivárna egy képkockát, az pedig lassítva menne.
        if (_state != GameState.Playing || seconds <= 0f)
        {
            return;
        }

        // Ha az előző még tart, az új váltja fel, nem adódnak össze.
        if (_stop != null)
        {
            StopCoroutine(_stop);
        }

        _stop = StartCoroutine(HoldTime(seconds));
    }

    private IEnumerator HoldTime(float seconds)
    {
        Time.timeScale = StopTimeScale;

        // Valódi időben várunk: a játék órája éppen most lassult a huszadára.
        yield return new WaitForSecondsRealtime(seconds);
        _stop = null;

        // Ha közben szünet vagy vereség jött, az óra már nem a mi dolgunk: a SetState állította be.
        if (_state == GameState.Playing)
        {
            Time.timeScale = 1f;
        }
    }

    private void PlayerHealth_Died()
    {
        // Előbb lefut a halál mozdulata, csak utána áll meg a játék.
        Invoke(nameof(ShowGameOver), _gameOverDelay);
    }

    private void ShowGameOver()
    {
        SetState(GameState.GameOver);
    }

    private void SetState(GameState state)
    {
        GameState previous = _state;
        _state = state;

        _pausePanel.SetActive(_state == GameState.Paused);
        _gameOverPanel.SetActive(_state == GameState.GameOver);
        _inventoryPanel.gameObject.SetActive(_state == GameState.Inventory);
        _optionsPanel.gameObject.SetActive(_state == GameState.Options);
        _dialogue.gameObject.SetActive(_state == GameState.Dialogue);

        if (_state == GameState.Playing)
        {
            Time.timeScale = 1f;
            _playerMap.Enable();
            PlaySound(_resumeSound);
        }
        else
        {
            // 0-s időskálánál a fizika és az animáció áll, a Time.deltaTime értéke 0.
            Time.timeScale = 0f;
            _playerMap.Disable();

            // A Pause és az Inventory akció is a Player csoport tagja: külön visszakapcsoljuk őket,
            // különben ugyanazzal a gombbal nem lehetne kilépni a panelből.
            _pauseAction.Enable();
            _inventoryAction.Enable();
        }

        if (_state == GameState.Paused)
        {
            _firstButton.Select();

            // A beállításokból visszalépve ne szóljon újra: a játék már eddig is állt.
            if (previous == GameState.Playing)
            {
                PlaySound(_pauseSound);
            }
        }
        else if (_state == GameState.GameOver)
        {
            _gameOverFirstButton.Select();
            PlaySound(_gameOverSound);
        }
        else if (_state == GameState.Inventory)
        {
            _inventoryPanel.Open();
            PlaySound(_pauseSound);
        }
        else if (_state == GameState.Options)
        {
            _optionsPanel.Open();
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (_uiSource == null || clip == null)
        {
            return;
        }

        // A hang lejátszása nem függ a Time.timeScale értékétől: álló játékidő mellett is megszólal.
        _uiSource.PlayOneShot(clip);
    }

    // Az időskála és az akciók állapota nem a jelenethez tartozik: jelenetváltáskor is megmarad.
    // Ha ez az objektum megszűnik (újratöltjük a pályát, vagy kilépünk a menübe), mindent visszaállítunk.
    private void OnDestroy()
    {
        Time.timeScale = 1f;
        _playerMap.Enable();

        if (_playerHealth != null)
        {
            _playerHealth.Died -= PlayerHealth_Died;
            _playerHealth.Damaged -= PlayerHealth_Damaged;
        }

        if (_playerTalk != null)
        {
            _playerTalk.Started -= PlayerTalk_Started;
        }

        if (_playerMelee != null)
        {
            _playerMelee.HitLanded -= PlayerMelee_HitLanded;
        }
    }
}
