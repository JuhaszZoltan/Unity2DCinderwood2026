using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Egy hős kártyája a választópanelen: arckép, név, leírás. Megnyomva ezzel a hőssel indul a játék.
/// </summary>
public class HeroCard : MonoBehaviour
{
    [Tooltip("Kit mutat ez a kártya.")]
    [SerializeField] private HeroData _hero;

    [Tooltip("A panel, amely elindítja a játékot.")]
    [SerializeField] private HeroPanel _panel;

    [SerializeField] private Button _button;
    [SerializeField] private Image _portrait;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;

    private void Awake()
    {
        _portrait.sprite = _hero.Portrait;
        _nameText.text = _hero.DisplayName;
        _descriptionText.text = _hero.Description;
    }

    public void Select()
    {
        _button.Select();
    }

    /// <summary>A kártya gombja hívja.</summary>
    public void Choose()
    {
        _panel.Choose(_hero);
    }
}
