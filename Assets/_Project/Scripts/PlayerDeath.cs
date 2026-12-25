using UnityEngine;

/// <summary>
/// A hős halála: elveszi az irányítást, és elindítja a halál animációját.
/// A Health Died eseményére iratkozik fel. Hogy a halál után mi történik a játékkal, arról a GameFlow dönt.
/// A hős GameObjectjére való.
/// </summary>
public class PlayerDeath : MonoBehaviour
{
    private Health _health;
    private PlayerMovement _movement;
    private HeroAction[] _actions;
    private PlayerItems _items;
    private PlayerInteract _interact;
    private Rigidbody2D _rigidbody;
    private Animator _animator;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<PlayerMovement>();

        // Minden képesség, akármelyik hősé: a közös alaposztály alapján mindet megtaláljuk.
        _actions = GetComponents<HeroAction>();
        _items = GetComponent<PlayerItems>();
        _interact = GetComponent<PlayerInteract>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _health.Died += Health_Died;
    }

    private void OnDisable()
    {
        _health.Died -= Health_Died;
    }

    private void Health_Died()
    {
        // A halott hős nem fut, nem iszik bájitalt, nem nyit kaput, és egyetlen képességét sem használja.
        _movement.enabled = false;
        _items.enabled = false;
        _interact.enabled = false;

        foreach (HeroAction action in _actions)
        {
            action.enabled = false;
        }

        // Vízszintesen megáll, függőlegesen a gravitáció viszi tovább.
        _rigidbody.linearVelocityX = 0f;

        // A halál mozdulata az Actions rétegen fut, és az utolsó képkockáján megáll (a clip nem ismétlődik).
        _animator.SetTrigger("Die");
    }
}
