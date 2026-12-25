using UnityEngine;

/// <summary>
/// A goblin viselkedése: állapotgép öt állapottal.
/// Járőrözik a platformján, a szélénél és a falnál megfordul. Ha a hős az észlelési zónájába lép,
/// felé fordul, egy pillanatra megtorpan (ez a felvezetés), majd rohamra indul, amíg a hős a zónában van,
/// vagy amíg a goblin a platform széléhez nem ér. Sérüléskor hátracsúszik.
/// Az Animator Speed paraméterét állítja; a sérülés és a halál jelzése az ősosztály (Enemy) dolga.
/// A goblin GameObjectjére való.
/// </summary>
public class Goblin : WalkingEnemy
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

    [Tooltip("Sérüléskor ekkora sebességgel csúszik hátra (unit/másodperc).")]
    [SerializeField] private float _hurtKnockback = 6f;

    private State _state = State.Patrol;

    // Visszaszámláló az aktuális állapothoz: felvezetésnél és sérülésnél az állapot hossza,
    // járőrözésnél az az idő, amíg a goblin még nem figyel a hősre.
    private float _stateTimer;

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

        // Az Animator ebből dönti el, hogy az álló vagy a futó mozdulat látsszon.
        Animator.SetFloat("Speed", Mathf.Abs(Body.linearVelocity.x));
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
            float directionToPlayer = DirectionTo(player.transform.position);

            if (!IsBlocked(directionToPlayer))
            {
                Turn(directionToPlayer);
                ChangeState(State.WindUp, _windUpTime);
                return;
            }
        }

        if (IsBlocked(Direction))
        {
            Turn(-Direction);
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
        if (FindPlayer() == null || IsBlocked(Direction))
        {
            ChangeState(State.Patrol, ScaleRest(_restTime));
        }
    }

    private void UpdateHurt()
    {
        if (_stateTimer <= 0f)
        {
            ChangeState(State.Patrol, 0f);
        }
    }

    private void ChangeState(State newState, float duration)
    {
        _state = newState;
        _stateTimer = duration;
    }

    protected override void ReactToHit(Vector2 sourcePosition)
    {
        base.ReactToHit(sourcePosition);

        // Arra néz, ahonnan a találat jött, és a másik irányba csúszik.
        Turn(DirectionTo(sourcePosition));
        Move(-_hurtKnockback);
        ChangeState(State.Hurt, HurtTime);
    }

    protected override void ReactToDeath()
    {
        base.ReactToDeath();
        ChangeState(State.Dead, 0f);
    }
}
