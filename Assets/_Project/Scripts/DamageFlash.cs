using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sebzésjelző: amikor a hős megsérül, a képernyő széle egy pillanatra vörösre vált, majd elhalványul.
/// Ha a hősnek már alig van életereje, nem tűnik el egészen: halványan látszik, amíg meg nem gyógyul.
/// A HUD egy teljes képernyős Image objektumára való; a kép alapállapotban teljesen átlátszó.
/// </summary>
[RequireComponent(typeof(Image))]
public class DamageFlash : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A villanás legerősebb átlátszatlansága: 0 = láthatatlan, 1 = teljesen takar.")]
    [SerializeField] private float _maxAlpha = 0.4f;

    [Tooltip("Ennyi másodperc alatt halványul el teljesen.")]
    [SerializeField] private float _fadeTime = 0.4f;

    [Tooltip("Az életerőnek ekkora hányada alatt a jelzés halványan megmarad (a GDD szerint 0.3).")]
    [SerializeField] private float _lowHealthRatio = 0.3f;

    [Tooltip("Ilyen átlátszatlanul marad meg, amíg kevés az életerő.")]
    [SerializeField] private float _lowHealthAlpha = 0.12f;

    private Health _health;
    private Image _image;
    private float _alpha;

    // Ide halványul vissza: 0, vagy kevés életerőnél a maradó érték.
    private float _restAlpha;

    private void Awake()
    {
        _image = GetComponent<Image>();
        SetAlpha(0f);
    }

    public void Bind(GameObject player)
    {
        _health = player.GetComponent<Health>();
        _health.Damaged += Health_Damaged;
        _health.Died += Health_Died;
        _health.HealthChanged += Health_HealthChanged;
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.Damaged -= Health_Damaged;
            _health.Died -= Health_Died;
            _health.HealthChanged -= Health_HealthChanged;
        }
    }

    private void Update()
    {
        if (_alpha == _restAlpha)
        {
            return;
        }

        // Egyenletes változás: _fadeTime másodperc alatt érne le _maxAlpha értékről 0-ra. Gyógyuláskor ugyanígy tűnik el.
        float step = _maxAlpha / _fadeTime * Time.deltaTime;
        SetAlpha(Mathf.MoveTowards(_alpha, _restAlpha, step));
    }

    private void Health_HealthChanged()
    {
        float ratio = (float)_health.CurrentHealth / _health.MaxHealth;
        _restAlpha = 0f;

        if (ratio <= _lowHealthRatio)
        {
            _restAlpha = _lowHealthAlpha;
        }
    }

    private void Health_Damaged(Vector2 sourcePosition)
    {
        SetAlpha(_maxAlpha);
    }

    private void Health_Died()
    {
        SetAlpha(_maxAlpha);
    }

    private void SetAlpha(float alpha)
    {
        _alpha = alpha;

        // A Color struct: a _image.color egy másolatot ad vissza, ezért előbb változóba tesszük,
        // azon módosítunk, és az egészet írjuk vissza.
        Color color = _image.color;
        color.a = _alpha;
        _image.color = color;
    }
}
