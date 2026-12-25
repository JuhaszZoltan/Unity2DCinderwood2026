using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A talajon járó ellenségek közös alapja: észreveszi a hőst egy téglalapban, jár, megfordul,
/// és tudja, mikor fogy el előtte a talaj, vagy mikor áll az útjában fal. Dinamikus Rigidbody 2D kell hozzá.
/// Hogy mikor merre megy, azt a leszármazottak döntik el (Goblin, Skeleton).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public abstract class WalkingEnemy : Enemy
{
    [Header("Észlelés")]
    [Tooltip("Az észlelési zóna közepe az ellenség helyéhez képest.")]
    [SerializeField] private Vector2 _detectionOffset = new Vector2(0f, 0.75f);

    [Tooltip("Az észlelési zóna szélessége és magassága unitban.")]
    [SerializeField] private Vector2 _detectionSize = new Vector2(8f, 1.5f);

    [Header("Talaj és fal")]
    [Tooltip("A talajt figyelő pont az ellenség előtt: X előre, Y a talp alá.")]
    [SerializeField] private Vector2 _ledgeCheckOffset = new Vector2(0.5f, -0.2f);

    [Tooltip("A falat figyelő pont az ellenség előtt: X előre, Y a talp fölé.")]
    [SerializeField] private Vector2 _wallCheckOffset = new Vector2(0.5f, 0.5f);

    [Tooltip("A figyelő pontok körének sugara.")]
    [SerializeField] private float _checkRadius = 0.1f;

    [Tooltip("Amit talajnak és falnak tekint: a Ground mellett a Default (láda) és az Enemy (a másik ellenség) is, hogy azoknál is megforduljon.")]
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _body;

    // Mit keresünk a figyelő pontoknál: a Ground Layer layereit, de a triggereket nem. A repülő szem az Enemy layeren
    // van, és a teste trigger: át lehet menni rajta, tehát nem fal.
    private ContactFilter2D _groundFilter;
    private readonly List<Collider2D> _groundHits = new List<Collider2D>();

    // Merre néz és megy: 1 jobbra, -1 balra.
    private float _direction = 1f;

    protected Rigidbody2D Body => _body;
    protected float Direction => _direction;

    protected override void Awake()
    {
        base.Awake();
        _body = GetComponent<Rigidbody2D>();

        _groundFilter.SetLayerMask(_groundLayer);
        _groundFilter.useTriggers = false;
    }

    // A rajzok jobbra néznek: ha balra megy, tükrözzük.
    protected void Turn(float direction)
    {
        _direction = direction;
        SpriteRenderer.flipX = direction < 0f;
    }

    protected void Move(float speed)
    {
        _body.linearVelocity = new Vector2(_direction * speed, _body.linearVelocity.y);
    }

    protected Collider2D FindPlayer()
    {
        Vector2 center = (Vector2)transform.position + _detectionOffset;
        return Physics2D.OverlapBox(center, _detectionSize, 0f, PlayerLayer);
    }

    // Merre van a megadott pont: 1 jobbra, -1 balra.
    protected float DirectionTo(Vector2 point)
    {
        if (point.x < transform.position.x)
        {
            return -1f;
        }

        return 1f;
    }

    // Igaz, ha a megadott irányban nem lehet továbbmenni: fal van ott, vagy elfogy a talaj.
    protected bool IsBlocked(float direction)
    {
        // A test valódi helyéből számolunk, nem a transform.position értékéből. Az Interpolate miatt
        // a kirajzolt hely gyors mozgásnál lemarad a collider mögött, és a falat figyelő pont
        // az ellenség saját colliderébe lógna (a maszkban az Enemy layer is benne van).
        Vector2 position = _body.position;
        Vector2 feetPoint = position + new Vector2(0f, _ledgeCheckOffset.y);
        Vector2 ledgePoint = position + new Vector2(direction * _ledgeCheckOffset.x, _ledgeCheckOffset.y);
        Vector2 wallPoint = position + new Vector2(direction * _wallCheckOffset.x, _wallCheckOffset.y);

        bool isGrounded = IsSolidAt(feetPoint);
        bool hasGroundAhead = IsSolidAt(ledgePoint);
        bool hasWallAhead = IsSolidAt(wallPoint);

        // A levegőben (például hátracsúszás után a szélen túl) nincs értelme szélről beszélni.
        bool isAtLedge = isGrounded && !hasGroundAhead;

        return isAtLedge || hasWallAhead;
    }

    private bool IsSolidAt(Vector2 point)
    {
        return Physics2D.OverlapCircle(point, _checkRadius, _groundFilter, _groundHits) > 0;
    }

    // A kikapcsolt szimulációjú test megáll, és a colliderei sem érnek többé semmihez:
    // a holt ellenség nem sebez, és a tűzgolyó is átrepül rajta.
    protected override void ReactToDeath()
    {
        _body.linearVelocity = Vector2.zero;
        _body.simulated = false;
    }

    // Segédrajz a Scene nézetben: sárga az észlelési zóna, kék a talajt és a falat figyelő három pont.
    protected virtual void OnDrawGizmosSelected()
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
