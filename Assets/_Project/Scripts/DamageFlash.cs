using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Sebzésjelző: amikor a hős megsérül, a képernyőt egy pillanatra vörös réteg borítja, majd elhalványul.
/// A HUD egy teljes képernyős Image objektumára való; a kép alapállapotban teljesen átlátszó.
/// </summary>
[RequireComponent(typeof(Image))]
public class DamageFlash : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A villanás legerősebb átlátszatlansága: 0 = láthatatlan, 1 = teljesen takar.")]
    [SerializeField] private float _maxAlpha = 0.25f;

    [Tooltip("Ennyi másodperc alatt halványul el teljesen.")]
    [SerializeField] private float _fadeTime = 0.4f;

    private Health _health;
    private Image _image;
    private float _alpha;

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
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.Damaged -= Health_Damaged;
            _health.Died -= Health_Died;
        }
    }

    private void Update()
    {
        if (_alpha <= 0f)
        {
            return;
        }

        // Egyenletes halványulás: _fadeTime másodperc alatt ér le _maxAlpha értékről 0-ra.
        float step = _maxAlpha / _fadeTime * Time.deltaTime;
        SetAlpha(Mathf.MoveTowards(_alpha, 0f, step));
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
