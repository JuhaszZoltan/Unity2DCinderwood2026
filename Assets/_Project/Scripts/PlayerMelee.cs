using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős közelharci támadása: egy vagy több összefűzött ütés. Az Attack akció az első mozdulatot indítja;
/// ha a játékos ütés közben újra megnyomja, a sorozat a következő mozdulattal folytatódik.
/// A sebzést és a folytatás pillanatát nem a gomb váltja ki, hanem az ütések clipjeire tett Animation Eventek
/// (Strike, OpenCombo). A varázsló sorozata egyetlen ütés, a harcosé három.
/// Arra a GameObjectre való, amelyen a hős Animatora és Sprite Renderere van.
/// </summary>
public class PlayerMelee : HeroAction
{
    [Tooltip("Az ütés középpontja a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _attackOffset = new Vector2(1.1f, 1f);

    [Tooltip("Az ütés hatósugara unitban: ami ebben a körben van, azt eltalálja.")]
    [SerializeField] private float _attackRadius = 0.7f;

    [Tooltip("A sorozat ütéseinek sebzése, sorban. Ahány szám, annyi ütés fűzhető össze.")]
    [SerializeField] private int[] _damages = { 2 };

    [Tooltip("Mely layerek objektumait találhatja el az ütés. A hős saját layere (Player) ne legyen köztük.")]
    [SerializeField] private LayerMask _hitLayers;

    private InputAction _attackAction;

    // Hányadik ütésnél tart a sorozat (0: az első).
    private int _step;

    // Igaz, ha a játékos már megnyomta a gombot a következő ütéshez, de a mozdulat még nem ért oda.
    private bool _isQueued;

    // Igaz, ha a mozdulat már odaért: innentől a gomb azonnal folytatja a sorozatot.
    private bool _isComboOpen;

    /// <summary>Akkor szól, ha az ütés eltalált valami sebezhetőt. Egy ütésre legfeljebb egyszer.</summary>
    public event Action HitLanded;

    protected override void Awake()
    {
        base.Awake();
        _attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void Update()
    {
        if (!_attackAction.WasPressedThisFrame())
        {
            return;
        }

        if (IsFree())
        {
            StartCombo();
        }
        else if (GetActionState().IsTag("Attack"))
        {
            if (_isComboOpen)
            {
                ContinueCombo();
            }
            else
            {
                _isQueued = true;
            }
        }
    }

    private void StartCombo()
    {
        if (!TryPay())
        {
            return;
        }

        _step = 0;
        _isQueued = false;
        _isComboOpen = false;

        // Ha az előző sorozatot egy találat szakította félbe, a Combo trigger még a sorban állhat.
        Animator.ResetTrigger("Combo");
        Animator.SetTrigger("Attack");
    }

    private void ContinueCombo()
    {
        _isQueued = false;
        _isComboOpen = false;

        // Az utolsó ütés után nincs folytatás.
        if (_step + 1 >= _damages.Length)
        {
            return;
        }

        _step++;
        Animator.SetTrigger("Combo");
    }

    /// <summary>
    /// A találat pillanata. Nem a kód hívja, hanem az ütés clipjének Animation Eventje,
    /// azon a képkockán, amelyiken a fegyver lecsap.
    /// </summary>
    public void Strike()
    {
        Vector2 center = GetAttackPoint();

        // Minden collider, amely az ütés körébe lóg, és a megadott layerek egyikén van.
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, _attackRadius, _hitLayers);

        bool hasLanded = false;

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IDamageable target))
            {
                target.TakeDamage(_damages[_step], transform.position);
                hasLanded = true;
            }
        }

        if (hasLanded)
        {
            OnHitLanded();
        }
    }

    /// <summary>
    /// Innentől folytatható a sorozat. Ezt is Animation Event hívja, a találat utáni képkockán.
    /// </summary>
    public void OpenCombo()
    {
        if (_isQueued)
        {
            ContinueCombo();
        }
        else
        {
            _isComboOpen = true;
        }
    }

    private void OnHitLanded()
    {
        HitLanded?.Invoke();
    }

    // Az ütés középpontja világkoordinátában: a hős előtt, arra, amerre néz.
    private Vector2 GetAttackPoint()
    {
        Vector2 point = transform.position;
        point.x += Direction * _attackOffset.x;
        point.y += _attackOffset.y;
        return point;
    }

    // A Scene nézetben megrajzolja az ütés körét, ha a hős ki van jelölve.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetAttackPoint(), _attackRadius);
    }
}
