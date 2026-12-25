using UnityEngine;

/// <summary>
/// A csontváz viselkedése: állapotgép öt állapottal.
/// Lassan járőrözik; ha észreveszi a hőst, felé megy, és kardtávolságból lesújt. A sebzés pillanatát az ütés clipjére
/// tett Animation Event adja (Strike). Találat után egy pillanatra maga elé emeli a pajzsát: ilyenkor a szemből
/// érkező lövedéket megállítja (IProjectileBlocker), a közeli ütést nem. Ütés közben nem tud védekezni.
/// Az Animator Speed és Guard paraméterét állítja; a sérülés és a halál jelzése az ősosztály (Enemy) dolga.
/// A Skeleton GameObjectjére való.
/// </summary>
public class Skeleton : WalkingEnemy, IProjectileBlocker
{
    private enum State
    {
        Patrol,
        Chase,
        Attack,
        Guard,
        Dead
    }

    [Header("Mozgás")]
    [Tooltip("Járőrözés közben ennyi unitot tesz meg másodpercenként.")]
    [SerializeField] private float _patrolSpeed = 1.2f;

    [Tooltip("Ennyivel közeledik a hőshöz (unit/másodperc).")]
    [SerializeField] private float _chaseSpeed = 2.5f;

    [Header("Ütés")]
    [Tooltip("Ilyen közelről üt: a hős vízszintes távolsága unitban.")]
    [SerializeField] private float _attackDistance = 1.9f;

    [Tooltip("Az ütés mozdulatának hossza másodpercben: a Skeleton_Attack clip hossza.")]
    [SerializeField] private float _attackTime = 0.8f;

    [Tooltip("Két ütés kezdete között legalább ennyi másodperc telik el.")]
    [SerializeField] private float _attackInterval = 1.8f;

    [Tooltip("Az ütés középpontja a talpához képest, ha jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _strikeOffset = new Vector2(1.5f, 0.9f);

    [Tooltip("Az ütés hatósugara unitban.")]
    [SerializeField] private float _strikeRadius = 1f;

    [Tooltip("Ennyi életpontot vesz le (a GDD szerint 3: a legnagyobb a játékban).")]
    [SerializeField] private int _damage = 3;

    [Header("Pajzs")]
    [Tooltip("Találat után ennyi másodpercig tartja maga előtt a pajzsát (a GDD szerint 1).")]
    [SerializeField] private float _guardTime = 1f;

    [Tooltip("Akkor szól, amikor a pajzs megállít egy lövedéket.")]
    [SerializeField] private AudioClip _blockSound;

    [Tooltip("A hangot megszólaltató prefab (OneShotSound).")]
    [SerializeField] private OneShotSound _soundPrefab;

    // Ennél közelebb nem fordul a hős után: ha az éppen átugorja, ne kapkodja a fejét.
    private const float TurnDeadZone = 0.2f;

    private State _state = State.Patrol;

    // Visszaszámláló az aktuális állapothoz (ütés, pajzs), és a következő ütésig.
    private float _stateTimer;
    private float _attackTimer;

    private void Update()
    {
        _stateTimer -= Time.deltaTime;
        _attackTimer -= Time.deltaTime;

        switch (_state)
        {
            case State.Patrol:
                UpdatePatrol();
                break;
            case State.Chase:
                UpdateChase();
                break;
            case State.Attack:
            case State.Guard:
                UpdateWaiting();
                break;
        }

        Animator.SetFloat("Speed", Mathf.Abs(Body.linearVelocity.x));
        Animator.SetBool("Guard", _state == State.Guard);
    }

    private void FixedUpdate()
    {
        switch (_state)
        {
            case State.Patrol:
                Move(_patrolSpeed);
                break;
            case State.Chase:
                Move(GetChaseSpeed());
                break;
            case State.Attack:
            case State.Guard:
                Move(0f);
                break;
        }
    }

    private void UpdatePatrol()
    {
        if (FindPlayer() != null)
        {
            ChangeState(State.Chase, 0f);
            return;
        }

        if (IsBlocked(Direction))
        {
            Turn(-Direction);
        }
    }

    private void UpdateChase()
    {
        Collider2D player = FindPlayer();

        if (player == null)
        {
            ChangeState(State.Patrol, 0f);
            return;
        }

        float distance = Mathf.Abs(player.transform.position.x - transform.position.x);

        if (distance > TurnDeadZone)
        {
            Turn(DirectionTo(player.transform.position));
        }

        if (distance <= _attackDistance && _attackTimer <= 0f)
        {
            _attackTimer = ScaleRest(_attackInterval);
            Animator.SetTrigger("Attack");
            ChangeState(State.Attack, _attackTime);
        }
    }

    // Ütés és védekezés közben áll, és megvárja a végét.
    private void UpdateWaiting()
    {
        if (_stateTimer <= 0f)
        {
            ChangeState(State.Chase, 0f);
        }
    }

    // Üldözés közben is megáll a platform szélén, a fal előtt, és ha már kardtávolságban van.
    private float GetChaseSpeed()
    {
        Collider2D player = FindPlayer();

        if (player == null || IsBlocked(Direction))
        {
            return 0f;
        }

        if (Mathf.Abs(player.transform.position.x - transform.position.x) <= _attackDistance)
        {
            return 0f;
        }

        return _chaseSpeed;
    }

    private void ChangeState(State newState, float duration)
    {
        _state = newState;
        _stateTimer = duration;
    }

    /// <summary>
    /// A kard lecsap. A Skeleton_Attack clip Animation Eventje hívja, azon a képkockán, amelyiken az ív megjelenik.
    /// </summary>
    public void Strike()
    {
        if (Health.IsDead)
        {
            return;
        }

        Collider2D hit = Physics2D.OverlapCircle(GetStrikePoint(), _strikeRadius, PlayerLayer);

        if (hit != null && hit.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage, transform.position);
        }
    }

    public bool TryBlock(Vector2 hitPosition)
    {
        // Csak felemelt pajzzsal, és csak szemből.
        if (_state != State.Guard || DirectionTo(hitPosition) != Direction)
        {
            return false;
        }

        OneShotSound sound = Instantiate(_soundPrefab, transform.position, Quaternion.identity);
        sound.Play(_blockSound);
        return true;
    }

    protected override void ReactToHit(Vector2 sourcePosition)
    {
        // A sérülés mozdulatát nem kérjük az ősosztálytól: a csontváz arra a pajzsával felel.
        // Az elindult ütést végigviszi, a már felemelt pajzsot pedig nem tartja tovább minden újabb találattól,
        // különben sűrű ütésekkel örökre védekezésbe lehetne szorítani.
        if (_state == State.Attack || _state == State.Guard)
        {
            return;
        }

        Turn(DirectionTo(sourcePosition));
        ChangeState(State.Guard, _guardTime);
    }

    protected override void ReactToDeath()
    {
        base.ReactToDeath();
        ChangeState(State.Dead, 0f);
    }

    private Vector2 GetStrikePoint()
    {
        Vector2 point = transform.position;
        point.x += Direction * _strikeOffset.x;
        point.y += _strikeOffset.y;
        return point;
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetStrikePoint(), _strikeRadius);
    }
}
