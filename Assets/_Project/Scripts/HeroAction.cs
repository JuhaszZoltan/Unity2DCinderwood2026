using UnityEngine;

/// <summary>
/// A hősök képességeinek közös alapja: ismeri az Animatort, tudja, merre néz a hős, szabad-e éppen,
/// és ki tudja fizetni a képesség árát. Hogy a képesség mit csinál, azt a leszármazottak írják le
/// (PlayerMelee, PlayerCaster, PlayerBurst, PlayerDash, PlayerBow, PlayerVolley). Önmagában nem tehető objektumra.
/// </summary>
public abstract class HeroAction : MonoBehaviour
{
    // Az Animator Actions rétegének sorszáma (a Base Layer a 0.).
    private const int ActionsLayer = 1;

    [Tooltip("A képesség ára és üteme (a hős egyik gyerekobjektuma).")]
    [SerializeField] private Ability _ability;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private PlayerCrouch _crouch;

    protected Animator Animator => _animator;

    /// <summary>Merre néz a hős: 1 jobbra, -1 balra.</summary>
    protected float Direction
    {
        get
        {
            // A szerkesztőben (Play mód nélkül) az Awake még nem futott le, ott a hős jobbra néz.
            if (_spriteRenderer != null && _spriteRenderer.flipX)
            {
                return -1f;
            }

            return 1f;
        }
    }

    // A leszármazott felülírhatja, de akkor meg kell hívnia: base.Awake().
    protected virtual void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _crouch = GetComponent<PlayerCrouch>();
    }

    // Igaz, ha a hős éppen szabad: nem üt, nem varázsol, és nem most kapott találatot.
    // Ilyenkor az Actions réteg az Empty állapotban áll.
    protected bool IsFree()
    {
        return GetActionState().IsName("Empty") && !_animator.IsInTransition(ActionsLayer);
    }

    // Egy pont a hős előtt, világkoordinátában: az eltolás a talpához képest értendő, és arra tükröződik, amerre néz.
    // Guggolva annyival van lejjebb, amennyivel a hős alacsonyabb: így minden támadás lejjebbről indul.
    protected Vector2 GetFrontPoint(Vector2 offset)
    {
        Vector2 point = transform.position;
        point.x += Direction * offset.x;
        point.y += offset.y;

        // A szerkesztőben (Play mód nélkül) az Awake még nem futott le, ott a hős áll.
        if (_crouch != null)
        {
            point.y -= _crouch.HeightLoss;
        }

        return point;
    }

    // Az Actions réteg mostani állapota.
    protected AnimatorStateInfo GetActionState()
    {
        return _animator.GetCurrentAnimatorStateInfo(ActionsLayer);
    }

    // Megpróbálja kifizetni a képességet. Ha nem lehet, semmi nem változik, és hamisat ad vissza.
    protected bool TryPay()
    {
        return _ability.TryUse();
    }
}
