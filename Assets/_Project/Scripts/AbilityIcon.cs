using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Egy képesség ikonja a képességsávon. Három dolgot mutat: sötét, körbeforduló réteggel a hátralévő várakozást,
/// elszürkült ikonnal azt, hogy a képességet most nem lehet megfizetni, és rövid rázkódással meg hanggal azt,
/// hogy a játékos hiába nyomta meg a gombját. Mindent a hozzá kötött Ability komponensből olvas ki.
/// A HUD képességsávjának egy-egy ikonjára való.
/// </summary>
public class AbilityIcon : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A hős hányadik képességét mutatja. A sorszám 0-tól indul, a sorrend a képességek sorrendje a Player prefab Hierarchyjében.")]
    [SerializeField] private int _abilityIndex;

    [Tooltip("Az ikon képe.")]
    [SerializeField] private Image _icon;

    [Tooltip("A várakozást mutató sötét réteg (Image Type: Filled, Fill Method: Radial 360).")]
    [SerializeField] private Image _cooldownOverlay;

    [Tooltip("Az ikon színe, amikor a képességet nem lehet megfizetni.")]
    [SerializeField] private Color _unavailableColor = new Color(0.35f, 0.35f, 0.35f);

    [Tooltip("Az elutasítás hangja; a HUD AudioSource komponensén szól.")]
    [SerializeField] private AudioClip _deniedSound;

    [Tooltip("Ennyi másodpercig rázkódik az ikon elutasításkor.")]
    [SerializeField] private float _shakeTime = 0.25f;

    [Tooltip("A rázkódás legnagyobb kitérése képpontban.")]
    [SerializeField] private float _shakeDistance = 6f;

    private Ability _ability;
    private AudioSource _source;
    private RectTransform _iconTransform;
    private Vector2 _restPosition;
    private float _shakeTimer;

    private void Awake()
    {
        _source = GetComponentInParent<AudioSource>();
        _iconTransform = _icon.rectTransform;
        _restPosition = _iconTransform.anchoredPosition;
    }

    public void Bind(GameObject player)
    {
        // A GetComponentsInChildren fentről lefelé járja be a hierarchiát, ezért a sorrend mindig ugyanaz.
        Ability[] abilities = player.GetComponentsInChildren<Ability>();
        _ability = abilities[_abilityIndex];
        _ability.Denied += Ability_Denied;
        _icon.sprite = _ability.Icon;
    }

    private void OnDestroy()
    {
        if (_ability != null)
        {
            _ability.Denied -= Ability_Denied;
        }
    }

    private void Update()
    {
        if (_ability == null)
        {
            return;
        }

        _cooldownOverlay.fillAmount = _ability.CooldownFraction;

        if (_ability.CanAfford)
        {
            _icon.color = Color.white;
        }
        else
        {
            _icon.color = _unavailableColor;
        }

        UpdateShake();
    }

    private void Ability_Denied()
    {
        _shakeTimer = _shakeTime;

        if (_deniedSound != null && _source != null)
        {
            _source.PlayOneShot(_deniedSound);
        }
    }

    private void UpdateShake()
    {
        if (_shakeTimer <= 0f)
        {
            return;
        }

        // A HUD a szünetben is él, ezért nem a játék órájával számolunk, hanem a valódi idővel.
        _shakeTimer -= Time.unscaledDeltaTime;

        if (_shakeTimer <= 0f)
        {
            _iconTransform.anchoredPosition = _restPosition;
            return;
        }

        // Vízszintes rezgés: a szinusz gyorsan vált előjelet, a kitérés pedig az idő fogytával csökken.
        float strength = _shakeTimer / _shakeTime;
        float offset = Mathf.Sin(_shakeTimer * 60f) * _shakeDistance * strength;
        _iconTransform.anchoredPosition = _restPosition + new Vector2(offset, 0f);
    }
}
