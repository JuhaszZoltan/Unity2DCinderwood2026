using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős varázslata: a Cast akcióra tűzgolyót hoz létre a hős előtt, arra fordítva, amerre a hős néz.
/// Két varázslat között várakozási idő (cooldown) telik el.
/// Arra a GameObjectre való, amelyen a hős Sprite Renderere van (az irányt a flipX mutatja).
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerCaster : MonoBehaviour
{
    [Tooltip("A létrehozandó tűzgolyó prefabja (Firebolt).")]
    [SerializeField] private GameObject _fireboltPrefab;

    [Tooltip("Hol jelenik meg a tűzgolyó a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _castOffset = new Vector2(0.8f, 1f);

    [Tooltip("Várakozási idő két varázslat között, másodpercben (a GDD szerint 0.5).")]
    [SerializeField] private float _cooldown = 0.5f;

    private SpriteRenderer _spriteRenderer;
    private InputAction _castAction;

    // Visszaszámláló másodpercben; amíg pozitív, nem lehet újra varázsolni.
    private float _cooldownTimer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _castAction = InputSystem.actions.FindAction("Cast");
    }

    private void Update()
    {
        _cooldownTimer -= Time.deltaTime;

        if (_castAction.WasPressedThisFrame() && _cooldownTimer <= 0f)
        {
            Cast();
            _cooldownTimer = _cooldown;
        }
    }

    // Létrehoz egy tűzgolyót a hős előtt. Itt nem kell FixedUpdate: nem testet mozgatunk,
    // hanem új objektumot hozunk létre; a tűzgolyó a saját Start metódusában indul el.
    private void Cast()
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
