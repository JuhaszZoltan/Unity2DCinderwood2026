using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős varázslata: a Cast akcióra elindítja a varázslás animációját; a tűzgolyót a Player_Cast clip
/// Animation Eventje hozza létre (ReleaseFirebolt), amikor a mozdulat odaér. A tűzgolyó a hős előtt jelenik meg,
/// arra fordítva, amerre a hős néz. Hogy szabad-e varázsolni (letelt-e a várakozás, van-e elég mana),
/// azt a közös alap (HeroAction) és a hozzá kötött Ability dönti el.
/// Arra a GameObjectre való, amelyen a hős Animatora és Sprite Renderere van (az irányt a flipX mutatja).
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerCaster : HeroAction
{
    [Tooltip("A létrehozandó tűzgolyó prefabja (Firebolt).")]
    [SerializeField] private GameObject _fireboltPrefab;

    [Tooltip("Hol jelenik meg a tűzgolyó a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _castOffset = new Vector2(1.2f, 1.3f);

    private InputAction _castAction;

    protected override void Awake()
    {
        base.Awake();
        _castAction = InputSystem.actions.FindAction("Cast");
    }

    private void Update()
    {
        // A TryPay csak akkor fut le, ha a gombot megnyomták: a && a második feltételt
        // meg sem nézi, ha az első hamis. Így a mana csak valódi varázslatért fogy.
        if (_castAction.WasPressedThisFrame() && IsFree() && TryPay())
        {
            // Csak a mozdulat indul el; a tűzgolyót a clip Animation Eventje hozza létre.
            Animator.SetTrigger("Cast");
        }
    }

    /// <summary>
    /// Létrehoz egy tűzgolyót a hős előtt. Nem a kód hívja, hanem a Player_Cast clip Animation Eventje,
    /// azon a képkockán, amelyiken a varázslat elhagyja a hős kezét.
    /// </summary>
    public void ReleaseFirebolt()
    {
        Vector3 position = transform.position;
        position.x += Direction * _castOffset.x;
        position.y += _castOffset.y;

        // Jobbra néz: nincs elforgatás (identity). Balra néz: a tűzgolyó 180 fokkal elfordul.
        Quaternion rotation = Quaternion.identity;

        if (Direction < 0f)
        {
            rotation = Quaternion.Euler(0f, 0f, 180f);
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
