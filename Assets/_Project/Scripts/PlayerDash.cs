using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Vetődés: a Cast akcióra a hős egy pillanat alatt előrelendül arra, amerre néz, és közben nem sebezhető.
/// Negatív sebességgel hátrafelé visz: ez az íjász hátraugrása.
/// A mozgást a PlayerMovement végzi, a védettséget a Health adja: ez a script csak összehangolja őket.
/// A hős GameObjectjére való, a PlayerCaster helyett.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Health))]
public class PlayerDash : HeroAction
{
    [Tooltip("A vetődés sebessége unit/másodpercben, a futásnál jóval több. Negatív: a hős hátrafelé ugrik, és közben előrenéz.")]
    [SerializeField] private float _speed = 16f;

    [Tooltip("Ennyi másodpercig tart. A távolság a kettő szorzata: 16 × 0.2 = 3.2 unit.")]
    [SerializeField] private float _duration = 0.2f;

    private PlayerMovement _movement;
    private Health _health;
    private InputAction _castAction;

    protected override void Awake()
    {
        base.Awake();
        _movement = GetComponent<PlayerMovement>();
        _health = GetComponent<Health>();
        _castAction = InputSystem.actions.FindAction("Cast");
    }

    private void Update()
    {
        if (_castAction.WasPressedThisFrame() && IsFree() && TryPay())
        {
            // A Cast trigger itt a vetődés mozdulatát indítja: a clipet az Override Controller cseréli.
            Animator.SetTrigger("Cast");

            _movement.Push(new Vector2(Direction * _speed, 0f), _duration);
            _health.Protect(_duration);
        }
    }
}
