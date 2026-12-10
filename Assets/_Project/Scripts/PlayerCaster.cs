using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős varázslata: a Cast akcióra elindítja a varázslás animációját; a tűzgolyót a Player_Cast clip
/// Animation Eventje hozza létre (ReleaseFirebolt), amikor a mozdulat odaér. A tűzgolyó a hős előtt jelenik meg,
/// arra fordítva, amerre a hős néz. Két varázslat között várakozási idő (cooldown) telik el.
/// Arra a GameObjectre való, amelyen a hős Animatora és Sprite Renderere van (az irányt a flipX mutatja).
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerCaster : MonoBehaviour
{
    [Tooltip("A létrehozandó tűzgolyó prefabja (Firebolt).")]
    [SerializeField] private GameObject _fireboltPrefab;

    [Tooltip("Hol jelenik meg a tűzgolyó a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _castOffset = new Vector2(1.2f, 1.3f);

    [Tooltip("Várakozási idő két varázslat között, másodpercben (a GDD szerint 0.5).")]
    [SerializeField] private float _cooldown = 0.5f;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private InputAction _castAction;

    // Visszaszámláló másodpercben; amíg pozitív, nem lehet újra varázsolni.
    private float _cooldownTimer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _castAction = InputSystem.actions.FindAction("Cast");
    }

    private void Update()
    {
        _cooldownTimer -= Time.deltaTime;

        if (_castAction.WasPressedThisFrame() && _cooldownTimer <= 0f)
        {
            // Csak a mozdulat indul el; a tűzgolyót a clip Animation Eventje hozza létre.
            _animator.SetTrigger("Cast");
            _cooldownTimer = _cooldown;
        }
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
