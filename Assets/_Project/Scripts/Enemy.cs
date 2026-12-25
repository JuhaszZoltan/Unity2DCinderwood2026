using UnityEngine;

/// <summary>
/// Az ellenségek közös alapja: ismeri a saját életerejét és mozdulatait, tudja, hol keresse a hőst,
/// és mindenkinél ugyanúgy jelzi a sérülést (szín) és a halált (Die trigger, eltűnés).
/// Hogy az ellenség mit tesz még, amikor eltalálják, és hogyan áll meg holtan, azt a leszármazottak írják le
/// (Goblin, SporeMushroom, FlyingEye, Skeleton, EvilWizard). Önmagában nem tehető objektumra.
/// </summary>
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Minden ellenségnél")]
    [Tooltip("Ezen a layeren keresi a hőst (Player).")]
    [SerializeField] private LayerMask _playerLayer;

    [Tooltip("Sérülés után ennyi másodpercig marad elszíneződve.")]
    [SerializeField] private float _hurtTime = 0.3f;

    [Tooltip("Sérülés közben erre a színre vált.")]
    [SerializeField] private Color _hurtColor = new Color(1f, 0.5f, 0.5f);

    [Tooltip("Halál után ennyi másodperccel tűnik el a pályáról.")]
    [SerializeField] private float _corpseTime = 1.5f;

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Health _health;

    protected SpriteRenderer SpriteRenderer => _spriteRenderer;
    protected Animator Animator => _animator;
    protected Health Health => _health;
    protected LayerMask PlayerLayer => _playerLayer;
    protected float HurtTime => _hurtTime;

    // A leszármazott felülírhatja, de akkor meg kell hívnia: base.Awake().
    protected virtual void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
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

    /// <summary>
    /// Két támadás közti szünet hossza a választott nehézségen. A leszármazottak a pihenőiket ezen át kérdezik;
    /// a figyelmeztető mozdulat (felvezetés) hosszát nem.
    /// </summary>
    protected float ScaleRest(float seconds)
    {
        return seconds * GameSession.Difficulty.RestScale;
    }

    /// <summary>
    /// Mit tesz az ellenség, amikor eltalálják. Alapesetben lejátssza a sérülés mozdulatát; akinek ennyi elég,
    /// az nem írja felül. Aki felülírja, eldöntheti, meghívja-e ezt is: base.ReactToHit(sourcePosition).
    /// </summary>
    protected virtual void ReactToHit(Vector2 sourcePosition)
    {
        _animator.SetTrigger("Hurt");
    }

    /// <summary>
    /// Hogyan áll meg az ellenség, amikor meghal. A mozdulat már elindult. Erre mindenkinek válaszolnia kell.
    /// </summary>
    protected abstract void ReactToDeath();

    private void Health_Damaged(Vector2 sourcePosition)
    {
        _spriteRenderer.color = _hurtColor;

        // Ha közben újabb találat éri, az előző visszaszámlálást eldobjuk, és újat indítunk.
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), _hurtTime);

        ReactToHit(sourcePosition);
    }

    private void Health_Died()
    {
        CancelInvoke(nameof(ResetColor));
        ResetColor();

        _animator.SetTrigger("Die");
        Destroy(gameObject, _corpseTime);

        ReactToDeath();
    }

    private void ResetColor()
    {
        _spriteRenderer.color = Color.white;
    }
}
