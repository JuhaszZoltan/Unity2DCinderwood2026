using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A hős halála: elveszi az irányítást, elindítja a halál animációját,
/// majd rövid szünet után újraindítja a pályát. A Health Died eseményére iratkozik fel.
/// A hős GameObjectjére való.
/// </summary>
public class PlayerDeath : MonoBehaviour
{
    [Tooltip("Ennyi másodperc telik el a halál és a pálya újraindulása között.")]
    [SerializeField] private float _restartDelay = 1f;

    private Health _health;
    private PlayerMovement _movement;
    private PlayerCaster _caster;
    private PlayerMelee _melee;
    private PlayerBurst _burst;
    private PlayerItems _items;
    private PlayerInteract _interact;
    private Rigidbody2D _rigidbody;
    private Animator _animator;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<PlayerMovement>();
        _caster = GetComponent<PlayerCaster>();
        _melee = GetComponent<PlayerMelee>();
        _burst = GetComponent<PlayerBurst>();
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
        // A halott hős nem fut, nem varázsol, nem üt, nem robbant, nem iszik bájitalt és nem nyit kaput:
        // a hat scriptet kikapcsoljuk.
        _movement.enabled = false;
        _caster.enabled = false;
        _melee.enabled = false;
        _burst.enabled = false;
        _items.enabled = false;
        _interact.enabled = false;

        // Vízszintesen megáll, függőlegesen a gravitáció viszi tovább.
        _rigidbody.linearVelocityX = 0f;

        // A halál mozdulata az Actions rétegen fut, és az utolsó képkockáján megáll (a clip nem ismétlődik).
        _animator.SetTrigger("Die");

        Invoke(nameof(RestartLevel), _restartDelay);
    }

    private void RestartLevel()
    {
        // Az éppen futó jelenetet töltjük be újra: minden objektuma a mentett állapotából indul.
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
