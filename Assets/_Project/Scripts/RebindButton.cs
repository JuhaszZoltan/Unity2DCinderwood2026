using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Egy akció billentyűjét mutatja, és megnyomás után a következő leütött billentyűre köti át.
/// Az Esc megszakítja a várakozást. Olyan billentyűt, amelyet a játék már másra használ, nem fogad el.
/// Az Options panel gombsoraira való.
/// </summary>
public class RebindButton : MonoBehaviour
{
    [Tooltip("Az akció neve a Player akciócsoportban (például Jump).")]
    [SerializeField] private string _actionName;

    [Tooltip("A sor gombjának felirata: ide kerül a billentyű neve.")]
    [SerializeField] private TMP_Text _keyLabel;

    [Tooltip("A panel, amelynek szólni kell, amíg a gomb billentyűre vár.")]
    [SerializeField] private OptionsPanel _panel;

    private InputAction _action;
    private int _bindingIndex;
    private bool _wasEnabled;
    private string _previousOverride;
    private InputActionRebindingExtensions.RebindingOperation _operation;

    private void Awake()
    {
        _action = InputSystem.actions.FindAction("Player/" + _actionName);
        _bindingIndex = FindKeyboardBinding();
    }

    private void OnEnable()
    {
        ShowKey();
    }

    // Ha a panelt várakozás közben csukják be (például a Back gombra kattintva), a várakozásnak is vége.
    private void OnDisable()
    {
        if (_operation != null)
        {
            _operation.Cancel();
        }
    }

    /// <summary>Kiírja az akció mostani billentyűjét. A panel is hívja, miután mindent visszaállított.</summary>
    public void ShowKey()
    {
        _keyLabel.text = _action.GetBindingDisplayString(_bindingIndex);
    }

    /// <summary>A sor gombja hívja: innentől a következő billentyűre várunk.</summary>
    public void StartListening()
    {
        // Egérrel egy másik sort is meg lehet nyomni, miközben az első még vár: egyszerre csak egy várhat.
        if (_panel.IsListening)
        {
            return;
        }

        _keyLabel.text = "...";
        _panel.BeginListening();

        // Bekapcsolt akciót nem lehet átkötni.
        _wasEnabled = _action.enabled;
        _action.Disable();
        _previousOverride = _action.bindings[_bindingIndex].overridePath;

        // A kötés a Keyboard&Mouse sémába tartozik, ezért a művelet az egérgombokat is elfogadná: azokat külön ki kell zárni.
        _operation = _action.PerformInteractiveRebinding(_bindingIndex)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithControlsExcluding("<Mouse>")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(Operation_Completed)
            .OnCancel(Operation_Canceled)
            .Start();
    }

    private void Operation_Completed(InputActionRebindingExtensions.RebindingOperation operation)
    {
        string usedBy = FindActionUsingSameKey();

        if (usedBy == null)
        {
            GameSettings.SaveBindings();
            Finish("");
            return;
        }

        // Foglalt billentyű: visszatesszük, ami eddig volt.
        string key = _action.GetBindingDisplayString(_bindingIndex);
        RestorePreviousKey();
        Finish($"{key} is already used by {usedBy}.");
    }

    // Ha eddig az eredeti kötés élt, nincs mit visszatenni: a felülírást kell levenni.
    private void RestorePreviousKey()
    {
        if (_previousOverride == null)
        {
            _action.RemoveBindingOverride(_bindingIndex);
            return;
        }

        _action.ApplyBindingOverride(_bindingIndex, _previousOverride);
    }

    private void Operation_Canceled(InputActionRebindingExtensions.RebindingOperation operation)
    {
        Finish("");
    }

    private void Finish(string message)
    {
        // A művelet a háttérben memóriát foglal, amelyet nem a C# szemétgyűjtője takarít el: nekünk kell elengedni.
        _operation.Dispose();
        _operation = null;

        if (_wasEnabled)
        {
            _action.Enable();
        }

        ShowKey();
        _panel.EndListening(message);
    }

    // Egy akciónak több kötése is van (billentyű, egér, kontroller): az első billentyűset írjuk át.
    private int FindKeyboardBinding()
    {
        for (int i = 0; i < _action.bindings.Count; i++)
        {
            if (_action.bindings[i].path.StartsWith("<Keyboard>"))
            {
                return i;
            }
        }

        Debug.LogError($"A(z) {_actionName} akciónak nincs billentyűkötése.", this);
        return 0;
    }

    // Megkeresi, melyik másik akció használja ugyanezt a billentyűt. Ha egyik sem, null a válasz.
    private string FindActionUsingSameKey()
    {
        string path = _action.bindings[_bindingIndex].effectivePath;

        foreach (InputAction other in _action.actionMap.actions)
        {
            if (other == _action)
            {
                continue;
            }

            foreach (InputBinding binding in other.bindings)
            {
                if (binding.effectivePath == path)
                {
                    return other.name;
                }
            }
        }

        return null;
    }
}
