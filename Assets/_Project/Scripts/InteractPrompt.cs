using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Application = UnityEngine.Device.Application;

/// <summary>
/// Gombjelzés: ha a hős olyan dolog mellett áll, amellyel kezdhet valamit (IInteractable), kiírja a feje fölé,
/// mit tehet, és számítógépen azt is, melyik gombbal. A gomb neve a játékos utoljára használt eszközéhez igazodik.
/// A HUD InteractPrompt objektumára való.
/// </summary>
// A kamera a LateUpdate-ben áll a helyére, 100-as sorszámmal (9. fejezet): a feliratnak csak utána szabad igazodnia.
[DefaultExecutionOrder(200)]
public class InteractPrompt : MonoBehaviour, IPlayerBindable
{
    // A két control scheme neve, pontosan úgy, ahogy az Input Actions ablakban szerepel.
    private const string KeyboardScheme = "Keyboard&Mouse";
    private const string GamepadScheme = "Gamepad";

    [Tooltip("A felirat háttere: ez jelenik meg és tűnik el.")]
    [SerializeField] private GameObject _panel;

    [Tooltip("A felirat szövege.")]
    [SerializeField] private TMP_Text _label;

    [Tooltip("A felirat helye a hős talpához képest, unitban.")]
    [SerializeField] private Vector2 _offset = new Vector2(0f, 2.4f);

    private PlayerInteract _interact;
    private Camera _camera;
    private InputAction _action;
    private string _scheme = KeyboardScheme;

    private void Awake()
    {
        _action = InputSystem.actions.FindAction("Interact");
        _panel.SetActive(false);
    }

    private void OnEnable()
    {
        _action.actionMap.actionTriggered += PlayerMap_ActionTriggered;
    }

    private void OnDisable()
    {
        _action.actionMap.actionTriggered -= PlayerMap_ActionTriggered;
    }

    public void Bind(GameObject player)
    {
        _interact = player.GetComponent<PlayerInteract>();
        _camera = Camera.main;
    }

    private void LateUpdate()
    {
        string prompt = GetPrompt();

        if (prompt == "")
        {
            _panel.SetActive(false);
            return;
        }

        _panel.SetActive(true);
        _label.text = GetText(prompt);

        // A HUD képpontokban mér, a pálya unitokban: a kamera számolja át az egyiket a másikra.
        Vector3 point = _interact.transform.position + (Vector3)_offset;
        _panel.transform.position = _camera.WorldToScreenPoint(point);
    }

    // Telefonon nincs gombnév: a használat gombja ott van a képernyőn, a kéz ikonjával.
    private string GetText(string prompt)
    {
        if (Application.isMobilePlatform)
        {
            return prompt;
        }

        return $"[{GetButtonName()}]  {prompt}";
    }

    private string GetPrompt()
    {
        // Álló játékban (szünet, táska, beszélgetés) nincs mit megnyomni.
        if (Time.timeScale == 0f || _interact == null || _interact.Target == null)
        {
            return "";
        }

        return _interact.Target.GetPrompt(_interact.gameObject);
    }

    // Egy akciónak eszközönként van kötése: azt keressük meg, amelyik a most használt eszközé.
    private string GetButtonName()
    {
        int index = _action.GetBindingIndex(InputBinding.MaskByGroup(_scheme));
        return _action.GetBindingDisplayString(index);
    }

    // A Player akciócsoport bármelyik akciója ideszól: ebből tudjuk, melyik eszköz van a játékos kezében.
    private void PlayerMap_ActionTriggered(InputAction.CallbackContext context)
    {
        // Az elengedés nem érdekes, csak a lenyomás. A Look pedig az egér minden mozdulatára szól:
        // egy véletlen lökéstől ne váltson a felirat, amikor a játékos kezében kontroller van.
        if (!context.started || context.action.name == "Look")
        {
            return;
        }

        if (context.control.device is Gamepad)
        {
            _scheme = GamepadScheme;
        }
        else
        {
            _scheme = KeyboardScheme;
        }
    }
}
