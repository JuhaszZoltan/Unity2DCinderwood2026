using UnityEngine;

/// <summary>
/// A repülő szem viselkedése: egy rövid pályán lebeg, és ha a hős alá ér, megáll, eltátja a száját,
/// majd lecsap arra a helyre, ahol a hős abban a pillanatban van. Utána visszaszáll oda, ahonnan elindult.
/// A platformokon átrepül: kinematikus teste van, amelyet a script visz, és amelyet semmi nem állít meg.
/// Holtan a gravitáció veszi át, és a földön terül el.
/// A sérülés és a halál jelzése az ősosztály (Enemy) dolga. A FlyingEye GameObjectjére való.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class FlyingEye : Enemy
{
    private enum State
    {
        Hover,
        WindUp,
        Dive,
        Return,
        Dead
    }

    [Header("Lebegés")]
    [Tooltip("A kezdőhelyétől ennyi unitra távolodik el jobbra és balra.")]
    [SerializeField] private float _hoverRange = 2f;

    [Tooltip("Lebegés közben ennyi unitot emelkedik és süllyed.")]
    [SerializeField] private float _hoverHeight = 0.3f;

    [Tooltip("Egy teljes oda-vissza út ideje másodpercben.")]
    [SerializeField] private float _hoverTime = 4f;

    [Header("Észlelés")]
    [Tooltip("A hőst egy ekkora téglalapban veszi észre, közvetlenül maga alatt: szélesség és mélység unitban.")]
    [SerializeField] private Vector2 _detectionSize = new Vector2(3f, 6f);

    [Header("Lecsapás")]
    [Tooltip("Ennyi másodpercig áll tátott szájjal, mielőtt lecsap.")]
    [SerializeField] private float _windUpTime = 0.5f;

    [Tooltip("A lecsapás sebessége unit/másodpercben.")]
    [SerializeField] private float _diveSpeed = 11f;

    [Tooltip("A visszatérés sebessége unit/másodpercben.")]
    [SerializeField] private float _returnSpeed = 3f;

    [Tooltip("Visszatérés után ennyi másodpercig csak lebeg, nem figyel a hősre.")]
    [SerializeField] private float _restTime = 1.5f;

    [Header("Halál")]
    [Tooltip("Az érintésre sebző gyerekobjektum: halálkor kikapcsoljuk.")]
    [SerializeField] private GameObject _touchDamage;

    [Tooltip("Ekkora gravitációval zuhan le holtan.")]
    [SerializeField] private float _fallGravity = 3f;

    private Rigidbody2D _body;
    private Collider2D _collider;
    private State _state = State.Hover;

    // Visszaszámláló: felvezetésnél az állapot hossza, lebegésnél a pihenő.
    private float _stateTimer;

    // A lebegés közepe, és hogy hol tart a pályáján (másodpercben).
    private Vector2 _home;
    private float _hoverClock;

    // Ide csap le.
    private Vector2 _target;

    protected override void Awake()
    {
        base.Awake();
        _body = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _home = transform.position;
    }

    private void Update()
    {
        _stateTimer -= Time.deltaTime;

        if (_state == State.Hover)
        {
            UpdateHover();
        }
        else if (_state == State.WindUp)
        {
            UpdateWindUp();
        }
    }

    // A kinematikus testet a fizika ütemében visszük: minden lépésben megmondjuk, hol legyen.
    private void FixedUpdate()
    {
        switch (_state)
        {
            case State.Hover:
                _hoverClock += Time.fixedDeltaTime;
                FlyTo(GetHoverPoint(), _diveSpeed);
                break;
            case State.Dive:
                if (FlyTo(_target, _diveSpeed))
                {
                    ChangeState(State.Return, 0f);
                }

                break;
            case State.Return:
                // A lebegés órája közben állt, ezért pontosan oda tér vissza, ahonnan elindult.
                if (FlyTo(GetHoverPoint(), _returnSpeed))
                {
                    ChangeState(State.Hover, ScaleRest(_restTime));
                }

                break;
        }
    }

    private void UpdateHover()
    {
        if (_stateTimer <= 0f && FindPlayer() != null)
        {
            Animator.SetTrigger("Attack");
            ChangeState(State.WindUp, _windUpTime);
        }
    }

    private void UpdateWindUp()
    {
        if (_stateTimer > 0f)
        {
            return;
        }

        Collider2D player = FindPlayer();

        // Aki a felvezetés alatt kilépett alóla, azt nem üldözi.
        if (player == null)
        {
            ChangeState(State.Hover, ScaleRest(_restTime));
            return;
        }

        _target = player.bounds.center;
        ChangeState(State.Dive, 0f);
    }

    // Egy lépés a megadott pont felé. Igaz, ha odaért.
    private bool FlyTo(Vector2 point, float speed)
    {
        Vector2 position = _body.position;
        Vector2 next = Vector2.MoveTowards(position, point, speed * Time.fixedDeltaTime);
        _body.MovePosition(next);

        // Függőleges útnál nem fordul: a pici eltéréstől ide-oda kapkodná a fejét.
        if (Mathf.Abs(next.x - position.x) > 0.001f)
        {
            SpriteRenderer.flipX = next.x < position.x;
        }

        return next == point;
    }

    // A lebegés pályája egy fekvő nyolcas: amíg egyszer oda-vissza megy, kétszer emelkedik és süllyed.
    private Vector2 GetHoverPoint()
    {
        float angle = _hoverClock / _hoverTime * 2f * Mathf.PI;
        return _home + new Vector2(Mathf.Sin(angle) * _hoverRange, Mathf.Sin(angle * 2f) * _hoverHeight);
    }

    private Collider2D FindPlayer()
    {
        return Physics2D.OverlapBox(GetDetectionCenter(), _detectionSize, 0f, PlayerLayer);
    }

    // A téglalap teteje a szemnél van, onnan lóg lefelé.
    private Vector2 GetDetectionCenter()
    {
        return (Vector2)transform.position + Vector2.down * (_detectionSize.y / 2f);
    }

    private void ChangeState(State newState, float duration)
    {
        _state = newState;
        _stateTimer = duration;
    }

    protected override void ReactToHit(Vector2 sourcePosition)
    {
        base.ReactToHit(sourcePosition);

        // A találat megtöri a lendületét: visszafordul.
        ChangeState(State.Return, 0f);
    }

    protected override void ReactToDeath()
    {
        ChangeState(State.Dead, 0f);
        _touchDamage.SetActive(false);

        // Eddig a script vitte, innentől a gravitáció: a triggerből igazi test lesz, hogy ne essen át a talajon.
        _body.bodyType = RigidbodyType2D.Dynamic;
        _body.gravityScale = _fallGravity;
        _collider.isTrigger = false;

        // Az élő ellenségeken essen át: különben egy goblin fején érne földet.
        _collider.excludeLayers = LayerMask.GetMask("Enemy");
    }

    // Élve a teste trigger és kinematikus, ezért ide csak a holttest jut el, amikor földet ér.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Animator.SetTrigger("Land");
        _body.simulated = false;
    }

    // Segédrajz a Scene nézetben: sárga az észlelési téglalap, zöld a lebegés két széle.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(GetDetectionCenter(), _detectionSize);

        Vector2 center = transform.position;

        if (Application.isPlaying)
        {
            center = _home;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawLine(center + Vector2.left * _hoverRange, center + Vector2.right * _hoverRange);
    }
}
