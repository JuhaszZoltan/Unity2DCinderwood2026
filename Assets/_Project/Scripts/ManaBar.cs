using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manacsík: a hős manáját mutatja egy kitöltődő képpel (Image, Image Type: Filled).
/// Ugyanúgy működik, mint az életcsík: a Mana ManaChanged eseményére rajzolja újra magát.
/// A HUD ManaBar objektumára való.
/// </summary>
public class ManaBar : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A kitöltés képe (Image Type: Filled).")]
    [SerializeField] private Image _fill;

    private Mana _mana;

    public void Bind(GameObject player)
    {
        _mana = player.GetComponent<Mana>();
        _mana.ManaChanged += Mana_ManaChanged;
        _fill.color = _mana.BarColor;
        Refresh();
    }

    private void OnDestroy()
    {
        if (_mana != null)
        {
            _mana.ManaChanged -= Mana_ManaChanged;
        }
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
