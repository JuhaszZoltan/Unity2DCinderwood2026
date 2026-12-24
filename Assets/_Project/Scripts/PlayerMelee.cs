using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős közelharci támadása, a botütés. Az Attack akcióra csak elindítja az ütés animációját;
/// a sebzést nem a gombnyomás váltja ki, hanem a Player_Attack clip negyedik képkockájára tett
/// Animation Event, amely a Strike metódust hívja: így a találat akkor történik, amikor a bot lecsap.
/// Arra a GameObjectre való, amelyen a hős Animatora és Sprite Renderere van.
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerMelee : MonoBehaviour
{
    [Tooltip("Az ütés középpontja a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _attackOffset = new Vector2(1.1f, 1f);

    [Tooltip("Az ütés hatósugara unitban: ami ebben a körben van, azt eltalálja.")]
    [SerializeField] private float _attackRadius = 0.7f;

    [Tooltip("Ennyi életpontot vesz le egy ütés (a GDD szerint 2).")]
    [SerializeField] private int _damage = 2;

    [Tooltip("A képesség ára és üteme (a StaffStrikeAbility gyerekobjektum).")]
    [SerializeField] private Ability _ability;

    [Tooltip("Mely layerek objektumait találhatja el az ütés. A hős saját layere (Player) ne legyen köztük.")]
    [SerializeField] private LayerMask _hitLayers;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private InputAction _attackAction;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        if (_attackAction.WasPressedThisFrame() && IsFree() && _ability.TryUse())
        {
            // Itt még senki nem sérül: csak a mozdulat indul el. A találat a Strike dolga.
            _animator.SetTrigger("Attack");
        }
    }

    // Igaz, ha a hős éppen szabad: nem üt, nem varázsol, és nem most kapott találatot.
    // Ezt az Animator Actions rétege tudja (a sorszáma 1, a Base Layer a 0.): ilyenkor az Empty állapotban áll.
    private bool IsFree()
    {
        return _animator.GetCurrentAnimatorStateInfo(1).IsName("Empty") && !_animator.IsInTransition(1);
    }

    /// <summary>
    /// A találat pillanata. Nem a kód hívja, hanem a Player_Attack clip Animation Eventje,
    /// azon a képkockán, amelyiken a bot lecsap.
    /// </summary>
    public void Strike()
    {
        // Minden collider, amely az ütés körébe lóg, és a megadott layerek egyikén van.
        Collider2D[] hits = Physics2D.OverlapCircleAll(GetAttackPoint(), _attackRadius, _hitLayers);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(_damage, transform.position);
            }
        }
    }

    // Az ütés középpontja világkoordinátában: a hős előtt, arra, amerre néz.
    private Vector2 GetAttackPoint()
    {
        Vector2 point = transform.position;
        point.y += _attackOffset.y;

        // A szerkesztőben (Play mód nélkül) az Awake még nem futott le, ott a hős jobbra néz.
        if (_spriteRenderer != null && _spriteRenderer.flipX)
        {
            point.x -= _attackOffset.x;
        }
        else
        {
            point.x += _attackOffset.x;
        }

        return point;
    }

    // A Scene nézetben megrajzolja az ütés körét, ha a hős ki van jelölve.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetAttackPoint(), _attackRadius);
    }
}
