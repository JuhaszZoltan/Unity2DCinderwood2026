using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manacsík: a hős manáját mutatja egy kitöltődő képpel (Image, Image Type: Filled).
/// Ugyanúgy működik, mint az életcsík: a Mana ManaChanged eseményére rajzolja újra magát.
/// A HUD ManaBar objektumára való.
/// </summary>
public class ManaBar : MonoBehaviour
{
    [Tooltip("Akinek a manáját mutatja (a hős).")]
    [SerializeField] private Mana _mana;

    [Tooltip("A kitöltés képe (Image Type: Filled).")]
    [SerializeField] private Image _fill;

    private void OnEnable()
    {
        _mana.ManaChanged += Mana_ManaChanged;
    }

    private void OnDisable()
    {
        _mana.ManaChanged -= Mana_ManaChanged;
    }

    // A Mana az Awake metódusában állítja be a kezdőértéket; a Start mindig az Awake-ek után fut.
    private void Start()
    {
        Refresh();
    }

    private void Mana_ManaChanged()
    {
        Refresh();
    }

    private void Refresh()
    {
        _fill.fillAmount = _mana.CurrentMana / _mana.MaxMana;
    }
}
