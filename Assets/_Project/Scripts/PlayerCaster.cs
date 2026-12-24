using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős varázslata: a Cast akcióra elindítja a varázslás animációját; a tűzgolyót a Player_Cast clip
/// Animation Eventje hozza létre (ReleaseFirebolt), amikor a mozdulat odaér. A tűzgolyó a hős előtt jelenik meg,
/// arra fordítva, amerre a hős néz. Hogy szabad-e varázsolni (letelt-e a várakozás, van-e elég mana),
/// azt nem ez a script dönti el, hanem a hozzá kötött Ability.
/// Arra a GameObjectre való, amelyen a hős Animatora és Sprite Renderere van (az irányt a flipX mutatja).
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerCaster : MonoBehaviour
{
    [Tooltip("A létrehozandó tűzgolyó prefabja (Firebolt).")]
    [SerializeField] private GameObject _fireboltPrefab;

    [Tooltip("Hol jelenik meg a tűzgolyó a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _castOffset = new Vector2(1.2f, 1.3f);

    [Tooltip("A képesség ára és üteme (a FireboltAbility gyerekobjektum).")]
    [SerializeField] private Ability _ability;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private InputAction _castAction;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _castAction = InputSystem.actions.FindAction("Cast");
    }

    private void Update()
    {
        // A TryUse csak akkor fut le, ha a gombot megnyomták: a && a második feltételt
        // meg sem nézi, ha az első hamis. Így a mana csak valódi varázslatért fogy.
        if (_castAction.WasPressedThisFrame() && IsFree() && _ability.TryUse())
        {
            // Csak a mozdulat indul el; a tűzgolyót a clip Animation Eventje hozza létre.
            _animator.SetTrigger("Cast");
        }
    }

    // Igaz, ha a hős éppen szabad: nem üt, nem varázsol, és nem most kapott találatot.
    // Ezt az Animator Actions rétege tudja (a sorszáma 1, a Base Layer a 0.): ilyenkor az Empty állapotban áll.
    private bool IsFree()
    {
        return _animator.GetCurrentAnimatorStateInfo(1).IsName("Empty") && !_animator.IsInTransition(1);
    }

    /// <summary>
    /// Létrehoz egy tűzgolyót a hős előtt. Nem a kód hívja, hanem a Player_Cast clip Animation Eventje,
    /// azon a képkockán, amelyiken a varázslat elhagyja a hős kezét.
    /// </summary>
    public void ReleaseFirebolt()
    {
        Vector3 position = transform.position;
        position.y += _castOffset.y;

        Quaternion rotation;

        if (_spriteRenderer.flipX)
        {
            // Balra néz: a tűzgolyó a hős bal oldalán jelenik meg, 180 fokkal elforgatva.
            position.x -= _castOffset.x;
            rotation = Quaternion.Euler(0f, 0f, 180f);
        }
        else
        {
            // Jobbra néz: nincs elforgatás (identity).
            position.x += _castOffset.x;
            rotation = Quaternion.identity;
        }

        Instantiate(_fireboltPrefab, position, rotation);
    }

    // A szerkesztőben megmutatja, hol jelenik meg a tűzgolyó (jobbra néző hősnél).
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + new Vector3(_castOffset.x, _castOffset.y, 0f), 0.1f);
    }
}
