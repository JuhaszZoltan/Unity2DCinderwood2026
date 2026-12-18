using UnityEngine;

/// <summary>
/// A spóragomba viselkedése: egy helyben áll, és lő.
/// Ha a hős az észlelési körébe lép, felé fordul, és megadott időközönként elindítja a támadás mozdulatát.
/// A spórát nem ez a script időzíti, hanem a mozdulat: a SporeMushroom_Attack clip Animation Eventje
/// hívja meg a ReleaseSpore metódust azon a képkockán, amelyiken a kalapból kirepülnek a spórák.
/// A spóra arra indul, ahol a hős abban a pillanatban van.
/// A Health Damaged és Died eseményére iratkozik fel, és az Animator három triggerét húzza meg
/// (Attack, Hurt, Die). A gomba GameObjectjére való.
/// </summary>
public class SporeMushroom : MonoBehaviour
{
    [Header("Észlelés")]
    [Tooltip("Ekkora sugarú körben veszi észre a hőst (a GDD szerint 8 unit).")]
    [SerializeField] private float _detectionRadius = 8f;

    [Tooltip("Ezen a layeren keresi a hőst (Player).")]
    [SerializeField] private LayerMask _playerLayer;

    [Header("Lövés")]
    [Tooltip("A spóra prefabja (Spore).")]
    [SerializeField] private Spore _sporePrefab;

    [Tooltip("Innen indul a spóra, a gomba helyéhez képest: a kalap közepe.")]
    [SerializeField] private Vector2 _shootOffset = new Vector2(0f, 1.1f);

    [Tooltip("Két lövés között ennyi másodperc telik el (a GDD szerint 2).")]
    [SerializeField] private float _shootInterval = 2f;

    [Header("Sérülés és halál")]
    [Tooltip("Sérülés után ennyi másodpercig marad piros.")]
    [SerializeField] private float _hurtTime = 0.3f;

    [Tooltip("Sérülés közben erre a színre vált.")]
    [SerializeField] private Color _hurtColor = new Color(1f, 0.5f, 0.5f);

    [Tooltip("Halál után ennyi másodperccel tűnik el a pályáról.")]
    [SerializeField] private float _corpseTime = 1.5f;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Collider2D _collider;
    private Health _health;

    // Visszaszámláló a következő lövésig.
    private float _shootTimer;

    // Akit a gomba utoljára megcélzott: a hős collidere. A lövés pillanatában ennek a helyére célzunk.
    private Collider2D _target;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.Damaged += Health_Damaged;
        _health.Died += Health_Died;
    }

    private void OnDisable()
    {
        _health.Damaged -= Health_Damaged;
        _health.Died -= Health_Died;
    }

    private void Update()
    {
        if (_health.IsDead)
        {
            return;
        }

        _shootTimer -= Time.deltaTime;

        Collider2D player = FindPlayer();

        if (player == null)
        {
            return;
        }

        // A gomba rajza jobbra néz: ha a hős balra van tőle, tükrözzük.
        _spriteRenderer.flipX = player.bounds.center.x < transform.position.x;

        if (_shootTimer <= 0f)
        {
            // Itt csak a mozdulat indul el. A spóra akkor jön létre, amikor a clip a ReleaseSpore metódust hívja.
            _target = player;
            _shootTimer = _shootInterval;
            _animator.SetTrigger("Attack");
        }
    }

    /// <summary>
    /// A spóra kilövése. A SporeMushroom_Attack clip Animation Eventje hívja meg.
    /// </summary>
    public void ReleaseSpore()
    {
        if (_health.IsDead || _target == null)
        {
            return;
        }

        Vector2 origin = GetShootOrigin();

        // Irányvektor: a célpontból kivonjuk a kiindulópontot. A hosszával itt nem kell törődni,
        // a Launch egységnyire igazítja.
        Vector2 direction = (Vector2)_target.bounds.center - origin;

        Spore spore = Instantiate(_sporePrefab, origin, Quaternion.identity);
        spore.Launch(direction);
    }

    private Collider2D FindPlayer()
    {
        return Physics2D.OverlapCircle(GetShootOrigin(), _detectionRadius, _playerLayer);
    }

    private Vector2 GetShootOrigin()
    {
        return (Vector2)transform.position + _shootOffset;
    }

    private void Health_Damaged(Vector2 sourcePosition)
    {
        _spriteRenderer.color = _hurtColor;
        _animator.SetTrigger("Hurt");

        // Ha közben újabb találat éri, az előző visszaszámlálást eldobjuk, és újat indítunk.
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), _hurtTime);
    }

    private void ResetColor()
    {
        _spriteRenderer.color = Color.white;
    }

    private void Health_Died()
    {
        // A gombának nincs Rigidbody 2D-je, ezért a collidert kapcsoljuk ki:
        // a holt gombát nem éri több találat, és a tűzgolyó is átrepül rajta.
        _collider.enabled = false;

        CancelInvoke(nameof(ResetColor));
        ResetColor();

        _animator.SetTrigger("Die");
        Destroy(gameObject, _corpseTime);
    }

    // Segédrajz a Scene nézetben: sárga az észlelési kör, piros a pont, ahonnan a spóra indul.
    private void OnDrawGizmosSelected()
    {
        Vector2 origin = GetShootOrigin();

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin, _detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(origin, 0.1f);
    }
}
