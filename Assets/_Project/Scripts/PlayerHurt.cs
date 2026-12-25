using UnityEngine;

/// <summary>
/// A hős reakciója a sérülésre: elindul a sérülés animációja, a hős a sebzés forrásától elfelé lökődik,
/// villog, amíg a védett ideje tart, és a kép megrázkódik.
/// A Health Damaged eseményére iratkozik fel. A hős GameObjectjére való.
/// </summary>
public class PlayerHurt : MonoBehaviour
{
    [Tooltip("A visszalökés sebessége unit/másodpercben: X vízszintesen (a forrástól elfelé), Y felfelé.")]
    [SerializeField] private Vector2 _knockbackVelocity = new Vector2(6f, 8f);

    [Tooltip("Ennyi másodpercig nem irányítható a hős a visszalökés alatt.")]
    [SerializeField] private float _knockbackDuration = 0.2f;

    [Tooltip("A villogás üteme: ennyi másodpercenként vált a látható és a láthatatlan között.")]
    [SerializeField] private float _flashInterval = 0.1f;

    [Tooltip("A képernyőrázkódás indítója (ugyanezen a GameObjecten).")]
    [SerializeField] private ScreenShake _shake;

    private Health _health;
    private PlayerMovement _movement;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;

    // Ennyi másodpercig villog még. A sérülés indítja, nem a védettség: a vetődő harcos is védett, de nem villog.
    private float _flashTimer;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _movement = GetComponent<PlayerMovement>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    // Feliratkozás és leiratkozás mindig párban: amit az OnEnable felvesz, azt az OnDisable leadja.
    private void OnEnable()
    {
        _health.Damaged += Health_Damaged;
    }

    private void OnDisable()
    {
        _health.Damaged -= Health_Damaged;
    }

    private void Health_Damaged(Vector2 sourcePosition)
    {
        _flashTimer = _health.InvulnerableTime;
        _shake.Shake();

        // A sérülés mozdulata bármelyik másik mozdulatot megszakítja (Any State átmenet az Actions rétegen).
        _animator.SetTrigger("Hurt");

        // A forrástól elfelé lökjük a hőst: ha a forrás tőle jobbra van, balra repül.
        float direction = 1f;

        if (sourcePosition.x > transform.position.x)
        {
            direction = -1f;
        }

        Vector2 velocity = new Vector2(direction * _knockbackVelocity.x, _knockbackVelocity.y);
        _movement.Push(velocity, _knockbackDuration);
    }

    private void Update()
    {
        _flashTimer -= Time.deltaTime;

        if (_flashTimer > 0f)
        {
            // A találat óta eltelt idő páros és páratlan szakaszai váltják egymást: látszik, nem látszik, látszik…
            // A találattól számoljuk, ezért a megállított pillanatban a hős biztosan látszik.
            float elapsed = _health.InvulnerableTime - _flashTimer;
            int phase = Mathf.FloorToInt(elapsed / _flashInterval);
            _spriteRenderer.enabled = phase % 2 == 0;
        }
        else
        {
            _spriteRenderer.enabled = true;
        }
    }
}
