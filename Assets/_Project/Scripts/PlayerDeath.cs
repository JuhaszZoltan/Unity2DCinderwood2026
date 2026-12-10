using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A hős halála: elveszi az irányítást, megállítja az animációt, elsötétíti a hőst,
/// majd rövid szünet után újraindítja a pályát. A Health Died eseményére iratkozik fel.
/// A hős GameObjectjére való.
/// </summary>
public class PlayerDeath : MonoBehaviour
{
    [Tooltip("Ennyi másodperc telik el a halál és a pálya újraindulása között.")]
    [SerializeField] private float _restartDelay = 1f;

    [Tooltip("Erre a színre vált a halott hős (amíg nincs halál-animációja).")]
    [SerializeField] private Color _deadColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private Health _health;
    private PlayerMovement _movement;
    private PlayerCaster _caster;
    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<PlayerMovement>();
        _caster = GetComponent<PlayerCaster>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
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
        // A halott hős nem fut és nem varázsol: a két scriptet kikapcsoljuk.
        _movement.enabled = false;
        _caster.enabled = false;

        // Vízszintesen megáll, függőlegesen a gravitáció viszi tovább.
        _rigidbody.linearVelocityX = 0f;

        // Az animáció megáll az utolsó képkockán, a hős elsötétül.
        _animator.enabled = false;
        _spriteRenderer.color = _deadColor;

        Invoke(nameof(RestartLevel), _restartDelay);
    }

    private void RestartLevel()
    {
        // Az éppen futó jelenetet töltjük be újra: minden objektuma a mentett állapotából indul.
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
