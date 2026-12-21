using UnityEngine;

/// <summary>
/// A goblin viselkedése: állapotgép öt állapottal.
/// Járőrözik a platformján, a szélénél és a falnál megfordul. Ha a hős az észlelési zónájába lép,
/// felé fordul, egy pillanatra megtorpan (ez a felvezetés), majd rohamra indul, amíg a hős a zónában van,
/// vagy amíg a goblin a platform széléhez nem ér. Sérüléskor hátracsúszik, halálkor megáll és eltűnik.
/// A Health Damaged és Died eseményére iratkozik fel, és az Animator három paraméterét állítja
/// (Speed, Hurt, Die). A goblin GameObjectjére való.
/// </summary>
public class Goblin : MonoBehaviour
{
    private enum State
    {
        Patrol,
        WindUp,
        Charge,
        Hurt,
        Dead
    }

    [Header("Mozgás")]
    [Tooltip("Járőrözés közben ennyi unitot tesz meg másodpercenként.")]
    [SerializeField] private float _patrolSpeed = 2f;

    [Tooltip("A roham sebessége unit/másodpercben. Legyen kisebb a hős sebességénél, hogy el lehessen futni előle.")]
    [SerializeField] private float _chargeSpeed = 5f;

    [Tooltip("A felvezetés hossza másodpercben: ennyi ideig áll a roham előtt (a GDD szerint 0,35).")]
    [SerializeField] private float _windUpTime = 0.35f;

    [Tooltip("Roham után ennyi másodpercig nem figyel a hősre, csak járőrözik.")]
    [SerializeField] private float _restTime = 1f;

    [Header("Észlelés")]
    [Tooltip("Az észlelési zóna közepe a goblin helyéhez képest.")]
    [SerializeField] private Vector2 _detectionOffset = new Vector2(0f, 0.75f);

    [Tooltip("Az észlelési zóna szélessége és magassága unitban.")]
    [SerializeField] private Vector2 _detectionSize = new Vector2(8f, 1.5f);

    [Tooltip("Ezen a layeren keresi a hőst (Player).")]
    [SerializeField] private LayerMask _playerLayer;

    [Header("Talaj és fal")]
    [Tooltip("A talajt figyelő pont a goblin előtt: X előre, Y a talp alá.")]
    [SerializeField] private Vector2 _ledgeCheckOffset = new Vector2(0.5f, -0.2f);

    [Tooltip("A falat figyelő pont a goblin előtt: X előre, Y a talp fölé.")]
    [SerializeField] private Vector2 _wallCheckOffset = new Vector2(0.5f, 0.5f);

    [Tooltip("A figyelő pontok körének sugara.")]
    [SerializeField] private float _checkRadius = 0.1f;

    [Tooltip("Amit talajnak és falnak tekint: a Ground mellett a Default (láda) és az Enemy (a másik ellenség) is, hogy azoknál is megforduljon.")]
    [SerializeField] private LayerMask _groundLayer;

    [Header("Sérülés és halál")]
    [Tooltip("Sérülés után ennyi másodpercig nem mozdul.")]
    [SerializeField] private float _hurtTime = 0.3f;

    [Tooltip("Sérüléskor ekkora sebességgel csúszik hátra (unit/másodperc).")]
    [SerializeField] private float _hurtKnockback = 6f;

    [Tooltip("Sérülés közben erre a színre vált.")]
    [SerializeField] private Color _hurtColor = new Color(1f, 0.5f, 0.5f);

    [Tooltip("Halál után ennyi másodperccel tűnik el a pályáról.")]
    [SerializeField] private float _corpseTime = 1.5f;

    private Rigidbody2D _body;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Health _health;

    private State _state = State.Patrol;

    // Visszaszámláló az aktuális állapothoz: felvezetésnél és sérülésnél az állapot hossza,
    // járőrözésnél az az idő, amíg a goblin még nem figyel a hősre.
    private float _stateTimer;

    // Merre néz és megy a goblin: 1 jobbra, -1 balra.
    private float _direction = 1f;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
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

    // A döntések: minden képkockában az aktuális állapot metódusa fut le, és csak az.
    private void Update()
    {
        _stateTimer -= Time.deltaTime;

        switch (_state)
        {
            case State.Patrol:
                UpdatePatrol();
                break;
            case State.WindUp:
                UpdateWindUp();
                break;
            case State.Charge:
                UpdateCharge();
                break;
            case State.Hurt:
                UpdateHurt();
                break;
        }

        _spriteRenderer.flipX = _direction < 0f;

        // Az Animator ebből dönti el, hogy az álló vagy a futó mozdulat látsszon.
        _animator.SetFloat("Speed", Mathf.Abs(_body.linearVelocity.x));
    }

    // A mozgás: a sebességet a fizika ütemében állítjuk, az állapot szerint.
    // Sérülés közben és holtan nem nyúlunk hozzá: a hátracsúszást a fizika intézi.
    private void FixedUpdate()
    {
        switch (_state)
        {
            case State.Patrol:
                Move(_patrolSpeed);
                break;
            case State.WindUp:
                Move(0f);
                break;
            case State.Charge:
                Move(_chargeSpeed);
                break;
        }
    }

    private void UpdatePatrol()
    {
        Collider2D player = FindPlayer();

        // Csak akkor indul felvezetés, ha a pihenő letelt, a hős a zónában van, és felé szabad az út.
        if (_stateTimer <= 0f && player != null)
        {
            float directionToPlayer = 1f;

            if (player.transform.position.x < transform.position.x)
            {
                directionToPlayer = -1f;
            }

            if (!IsBlocked(directionToPlayer))
            {
                _direction = directionToPlayer;
                ChangeState(State.WindUp, _windUpTime);
                return;
            }
        }

        if (IsBlocked(_direction))
        {
            _direction = -_direction;
        }
    }

    private void UpdateWindUp()
    {
        if (_stateTimer <= 0f)
        {
            ChangeState(State.Charge, 0f);
        }
    }

    private void UpdateCharge()
    {
        // A roham nem követi a hőst: amerre elindult, arra megy, amíg a hős a zónában van, és van előtte út.
        if (FindPlayer() == null || IsBlocked(_direction))
        {
            ChangeState(State.Patrol, _restTime);
        }
    }

    private void UpdateHurt()
    {
        if (_stateTimer <= 0f)
        {
            _spriteRenderer.color = Color.white;
            ChangeState(State.Patrol, 0f);
        }
    }

    private void ChangeState(State newState, float duration)
    {
        _state = newState;
        _stateTimer = duration;
    }

    private void Move(float speed)
    {
        _body.linearVelocity = new Vector2(_direction * speed, _body.linearVelocity.y);
    }

    private Collider2D FindPlayer()
    {
        Vector2 center = (Vector2)transform.position + _detectionOffset;
        return Physics2D.OverlapBox(center, _detectionSize, 0f, _playerLayer);
    }

    // Igaz, ha a megadott irányban nem lehet továbbmenni: fal van ott, vagy elfogy a talaj.
    private bool IsBlocked(float direction)
    {
        // A test valódi helyéből számolunk, nem a transform.position értékéből. Az Interpolate miatt
        // a kirajzolt hely gyors mozgásnál lemarad a collider mögött, és a falat figyelő pont
        // a goblin saját colliderébe lógna (a maszkban az Enemy layer is benne van).
        Vector2 position = _body.position;
        Vector2 feetPoint = position + new Vector2(0f, _ledgeCheckOffset.y);
        Vector2 ledgePoint = position + new Vector2(direction * _ledgeCheckOffset.x, _ledgeCheckOffset.y);
        Vector2 wallPoint = position + new Vector2(direction * _wallCheckOffset.x, _wallCheckOffset.y);

        bool isGrounded = Physics2D.OverlapCircle(feetPoint, _checkRadius, _groundLayer) != null;
        bool hasGroundAhead = Physics2D.OverlapCircle(ledgePoint, _checkRadius, _groundLayer) != null;
        bool hasWallAhead = Physics2D.OverlapCircle(wallPoint, _checkRadius, _groundLayer) != null;

        // A levegőben (például hátracsúszás után a szélen túl) nincs értelme szélről beszélni.
        bool isAtLedge = isGrounded && !hasGroundAhead;

        return isAtLedge || hasWallAhead;
    }

    private void Health_Damaged(Vector2 sourcePosition)
    {
        // A sebzés forrásától elfelé csúszik, és arra néz, ahonnan a találat jött.
        float awayDirection = 1f;

        if (sourcePosition.x > transform.position.x)
        {
            awayDirection = -1f;
        }

        _direction = -awayDirection;
        _body.linearVelocity = new Vector2(awayDirection * _hurtKnockback, _body.linearVelocity.y);
        _spriteRenderer.color = _hurtColor;
        _animator.SetTrigger("Hurt");
        ChangeState(State.Hurt, _hurtTime);
    }

    private void Health_Died()
    {
        ChangeState(State.Dead, 0f);

        // A kikapcsolt szimulációjú test megáll, és a colliderei sem érnek többé semmihez:
        // a holt goblin nem sebez, és a tűzgolyó is átrepül rajta.
        _body.linearVelocity = Vector2.zero;
        _body.simulated = false;

        _spriteRenderer.color = Color.white;
        _animator.SetTrigger("Die");
        Destroy(gameObject, _corpseTime);
    }

    // Segédrajz a Scene nézetben: sárga az észlelési zóna, kék a talajt és a falat figyelő három pont.
    private void OnDrawGizmosSelected()
    {
        Vector2 position = transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(position + _detectionOffset, _detectionSize);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(position + new Vector2(0f, _ledgeCheckOffset.y), _checkRadius);
        Gizmos.DrawWireSphere(position + new Vector2(_direction * _ledgeCheckOffset.x, _ledgeCheckOffset.y), _checkRadius);
        Gizmos.DrawWireSphere(position + new Vector2(_direction * _wallCheckOffset.x, _wallCheckOffset.y), _checkRadius);
    }
}
