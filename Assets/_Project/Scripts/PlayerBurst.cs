using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős legerősebb képessége, a parázsrobbanás (Ember Burst): a Burst akcióra a hős körül mindenkit megsebez.
/// Nincs felvezetése, a gombnyomás pillanatában hat; az ára egy töltet, amit az Ability von le.
/// A hős GameObjectjére való. A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerBurst : MonoBehaviour
{
    [Tooltip("A képesség ára és üteme (az EmberBurstAbility gyerekobjektum).")]
    [SerializeField] private Ability _ability;

    [Tooltip("A robbanás középpontja a hős talpához képest (unit).")]
    [SerializeField] private Vector2 _centerOffset = new Vector2(0f, 1f);

    [Tooltip("A robbanás hatósugara unitban (a GDD szerint 2.5).")]
    [SerializeField] private float _radius = 2.5f;

    [Tooltip("Ennyi életpontot vesz le mindenkitől, akit elér (a GDD szerint 5).")]
    [SerializeField] private int _damage = 5;

    [Tooltip("Mely layerek objektumait találhatja el. A hős saját layere (Player) ne legyen köztük.")]
    [SerializeField] private LayerMask _hitLayers;

    [Tooltip("A robbanás látványa és hangja (EmberBurstEffect prefab).")]
    [SerializeField] private GameObject _effectPrefab;

    private InputAction _burstAction;

    private void Awake()
    {
        _burstAction = InputSystem.actions.FindAction("Burst");
    }

    private void Update()
    {
        if (_burstAction.WasPressedThisFrame() && _ability.TryUse())
        {
            Burst();
        }
    }

    private void Burst()
    {
        Vector2 center = GetCenter();

        Instantiate(_effectPrefab, center, Quaternion.identity);

        // Minden collider, amely a robbanás körébe lóg, és a megadott layerek egyikén van.
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, _radius, _hitLayers);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
            {
                // A sebzés forrása a robbanás közepe: a visszalökés ettől a ponttól távolodva hat.
                target.TakeDamage(_damage, center);
            }
        }
    }

    private Vector2 GetCenter()
    {
        Vector2 center = transform.position;
        return center + _centerOffset;
    }

    // A Scene nézetben megrajzolja a robbanás körét, ha a hős ki van jelölve.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(GetCenter(), _radius);
    }
}
