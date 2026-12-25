using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Életcsík: egy Health életerejét mutatja egy kitöltődő képpel (Image, Image Type: Filled).
/// A hős csíkja a HUD-on van, az ellenségeké a fejük fölött lebeg; mindkettő ezt a scriptet használja.
/// Nem kérdezi le képkockánként az életerőt: a Health HealthChanged eseményére rajzolja újra magát.
/// </summary>
public class HealthBar : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A csík háttere; a kitöltés a gyereke. Elrejtéskor ezt kapcsoljuk ki.")]
    [SerializeField] private GameObject _background;

    [Tooltip("A kitöltés képe (Image Type: Filled).")]
    [SerializeField] private Image _fill;

    [Tooltip("Ha be van pipálva, a csík csak akkor látszik, ha a gazdája megsérült, és még él (ellenségek).")]
    [SerializeField] private bool _hideWhenFull;

    private Health _health;

    private void Awake()
    {
        // Az ellenség csíkja a gazdája gyereke, ezért magától megtalálja.
        // A HUD csíkja fölött nincs Health: az a hőst a Bind metóduson át kapja meg.
        Health owner = GetComponentInParent<Health>();

        if (owner != null)
        {
            SetHealth(owner);
        }
    }

    // A Health az Awake metódusában állítja be a kezdőértéket; a Start mindig az Awake-ek után fut,
    // ezért itt már biztosan a jó számot olvassuk ki.
    private void Start()
    {
        if (_health != null)
        {
            Refresh();
        }
    }

    public void Bind(GameObject player)
    {
        // Akinek már van gazdája (az ellenségek csíkja), annak nem a hős élete kell.
        if (_health != null)
        {
            return;
        }

        SetHealth(player.GetComponent<Health>());
        Refresh();
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.HealthChanged -= Health_HealthChanged;
        }
    }

    private void SetHealth(Health health)
    {
        _health = health;
        _health.HealthChanged += Health_HealthChanged;
    }

    private void Health_HealthChanged()
    {
        Refresh();
    }

    private void Refresh()
    {
        // A (float) nélkül egész osztás lenne: 5 / 6 eredménye 0.
        _fill.fillAmount = (float)_health.CurrentHealth / _health.MaxHealth;

        if (_hideWhenFull)
        {
            bool isDamaged = _health.CurrentHealth < _health.MaxHealth;
            _background.SetActive(isDamaged && !_health.IsDead);
        }
    }
}
