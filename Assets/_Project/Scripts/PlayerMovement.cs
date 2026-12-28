using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős mozgása: futás és ugrás. A Move akció alapján beállítja a Rigidbody 2D vízszintes sebességét,
/// a Jump akcióra felfelé löki a hőst (csak talajról), a hőst a haladás irányába fordítja,
/// és átadja az Animatornak, amit az a mozdulat kiválasztásához tudni akar (Speed, IsGrounded, VelocityY).
/// A Push metódussal kívülről rövid időre elvehető tőle az irányítás (sérülés, vetődés).
/// A guggolásról a PlayerCrouch dönt: guggolva a hős lassabb, és csak onnan ugorhat el, ahol fel is tud állni.
/// Ha a talaj mozog alatta (mozgó platform, lengő rönk), a hős vele megy.
/// Eseménnyel jelzi az elrugaszkodást és a földet érést (például a hangoknak).
/// Arra a GameObjectre való, amelyen a Rigidbody 2D, a Sprite Renderer és az Animator van;
/// a sprite pivotja a talpnál legyen, mert a talajt a script a transform.position körül keresi.
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
[RequireComponent(typeof(PlayerCrouch))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Futás")]
    [Tooltip("Futási sebesség unit/másodpercben (a GDD szerint 7).")]
    [SerializeField] private float _moveSpeed = 7f;

    [Header("Ugrás")]
    [Tooltip("Az elrugaszkodás függőleges sebessége unit/másodpercben. 3-as Gravity Scale mellett 13.7 ad kb. 3,2 unit magas ugrást.")]
    [SerializeField] private float _jumpVelocity = 13.7f;

    [Tooltip("Coyote time: ennyi ideig (másodperc) lehet még ugrani, miután a hős lelépett a talajról.")]
    [SerializeField] private float _coyoteTime = 0.1f;

    [Tooltip("Jump buffer: a földet érés előtt ennyivel (másodperc) lenyomott ugrás még számít.")]
    [SerializeField] private float _jumpBufferTime = 0.1f;

    [Tooltip("Ha a játékos felfelé menet elengedi a gombot, a függőleges sebesség ennyiszeresére csökken (0.5 = a fele).")]
    [SerializeField] private float _jumpCutMultiplier = 0.5f;

    [Header("Talajérzékelés")]
    [Tooltip("A talpnál vizsgált téglalap mérete unitban. Keskenyebb a kapszulánál, hogy a fal ne számítson talajnak.")]
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.6f, 0.1f);

    [Tooltip("Mely layerek számítanak talajnak: a pálya (Ground) és a szilárd tárgyak (Default). A triggereket a script kihagyja.")]
    [SerializeField] private LayerMask _groundLayer;

    [Tooltip("Aki ennél gyorsabban (unit/másodperc) emelkedik a talajhoz képest, az nem áll rajta: éppen átugrik egy egyirányú platformon.")]
    [SerializeField] private float _maxRisingSpeed = 3f;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private PlayerCrouch _crouch;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    // Mi számít talajnak: a Ground Layer mező layerei, de közülük csak a szilárd colliderek.
    private ContactFilter2D _groundFilter;

    // Ide kerülnek a talp alatt talált colliderek. Egyetlen lista van, a keresés minden lépésben újratölti.
    private readonly List<Collider2D> _groundHits = new List<Collider2D>();

    // A játékos szándéka: -1 (balra), 0 (áll) vagy 1 (jobbra). Az Update írja, a FixedUpdate olvassa.
    private float _moveInput;

    // A FixedUpdate frissíti a fizika állapotából.
    private bool _isGrounded;

    // Annak a talajnak a sebessége, amelyen a hős áll vagy utoljára állt. Álló talajon nulla, mozgó platformon a platformé.
    private Vector2 _groundVelocity;

    // Igaz az elrugaszkodástól addig, amíg a hős felfelé tart. Csak ilyenkor lehet a gomb elengedésével rövidíteni az ugrást.
    private bool _isJumping;

    // Visszaszámlálók másodpercben; amíg pozitívak, a hozzájuk tartozó feltétel teljesül.
    private float _coyoteTimer;
    private float _jumpBufferTimer;

    // Az Update jelzi, hogy a játékos felfelé menet elengedte a gombot; a FixedUpdate hajtja végre.
    private bool _jumpCutRequested;

    // Amíg pozitív (másodperc), a játékos nem irányít: a hőst a lökés viszi.
    private float _controlLockTimer;

    /// <summary>
    /// A futás sebességének szorzója a talajon: 1 a teljes sebesség, 0-nál a hős áll (például amíg felhúzza az íját).
    /// A levegőben nem hat: aki ugrás közben céloz, megtartja a lendületét.
    /// </summary>
    public float GroundSpeedFactor { get; set; } = 1f;

    /// <summary>
    /// Igaz, amíg a hős talajon áll. A kamera ebből tudja, melyik szinthez igazodjon.
    /// Az elrugaszkodás után a talajérzékelő a fizika következő lépéséig még igazat mond, a hős viszont már emelkedik:
    /// aki ugrik, az innen nézve az első pillanattól a levegőben van.
    /// </summary>
    public bool IsGrounded
    {
        get { return _isGrounded && !_isJumping; }
    }

    /// <summary>Akkor szól, amikor a hős elrugaszkodik.</summary>
    public event Action Jumped;

    /// <summary>Akkor szól, amikor a hős a levegőből talajra ér.</summary>
    public event Action Landed;

    private void Awake()
    {
        // Mindent egyszer keresünk meg, nem képkockánként.
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _crouch = GetComponent<PlayerCrouch>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");

        // A tüske és az ugrasztó gomba is a Default layeren van, de triggerek: azokon nem lehet megállni.
        _groundFilter.SetLayerMask(_groundLayer);
        _groundFilter.useTriggers = false;
    }

    /// <summary>
    /// Lökés: a hős a megadott sebességgel elindul, és rövid ideig nem irányítható.
    /// Ez a sérülés visszalökése és a harcos vetődése is.
    /// </summary>
    /// <param name="velocity">A lökés sebessége unit/másodpercben.</param>
    /// <param name="duration">Ennyi másodpercig nem írja felül a futás a vízszintes sebességet.</param>
    public void Push(Vector2 velocity, float duration)
    {
        _rigidbody.linearVelocity = velocity;
        _controlLockTimer = duration;
        _isJumping = false;
    }

    // A bemenetet képkockánként olvassuk, hogy a játékos szándéka mindig friss legyen.
    private void Update()
    {
        float x = _moveAction.ReadValue<Vector2>().x;

        // A nyers értékből csak az irányt tartjuk meg: átlós gombnyomásnál (W+D) az x csak kb. 0,71 lenne,
        // a gamepad karja pedig középállásban sem ad mindig pontosan nullát (ezért a 0,2-es küszöb).
        if (Mathf.Abs(x) < 0.2f)
        {
            _moveInput = 0f;
        }
        else
        {
            _moveInput = Mathf.Sign(x);
        }

        // A gombnyomás egyetlen képkockáig igaz, ezért megjegyezzük egy rövid időre (jump buffer):
        // a FixedUpdate akkor is megtalálja, ha csak később fut, vagy a hős csak egy pillanat múlva ér földet.
        if (_jumpAction.WasPressedThisFrame())
        {
            _jumpBufferTimer = _jumpBufferTime;
        }
        else
        {
            _jumpBufferTimer -= Time.deltaTime;
        }

        // Változó magasságú ugrás: ha a gombot felfelé menet engedik el, az ugrás rövidebb lesz.
        // Akit nem a saját ugrása visz felfelé (hanem például egy ugrasztó gomba), annál a gomb nem számít.
        if (_jumpAction.WasReleasedThisFrame() && _isJumping)
        {
            _jumpCutRequested = true;
        }

        // Megálláskor (0) egyik ág sem fut le: a hős arra néz tovább, amerre utoljára ment.
        if (_moveInput > 0f)
        {
            _spriteRenderer.flipX = false;
        }
        else if (_moveInput < 0f)
        {
            _spriteRenderer.flipX = true;
        }

        // A tényleges sebességet adjuk át, nem a szándékot: a falnak feszülő hős így nem fut helyben.
        // A talajhoz képest számoljuk: aki csak áll a mozgó platformon, az nem fut.
        // A lengő rönkön ez a különbség sosem pontosan nulla, ezért aki nem nyom irányt, annál nem is mérjük.
        float speed = 0f;

        if (_moveInput != 0f)
        {
            speed = Mathf.Abs(_rigidbody.linearVelocityX - _groundVelocity.x);
        }

        _animator.SetFloat("Speed", speed);
        _animator.SetBool("IsGrounded", _isGrounded);
        _animator.SetFloat("VelocityY", _rigidbody.linearVelocityY);
    }

    // A Rigidbody 2D-t a fizika ütemében mozgatjuk.
    private void FixedUpdate()
    {
        bool wasGrounded = _isGrounded;
        CheckGround();
        _crouch.Refresh(_isGrounded);

        // A felfelé tartó szakasz vége: innentől a hős esik, vagy talajon van.
        if (_rigidbody.linearVelocityY <= 0f)
        {
            _isJumping = false;
        }

        // Földet érés: az előző lépésben még a levegőben volt, most talajon áll.
        if (_isGrounded && !wasGrounded)
        {
            OnLanded();
        }

        // Coyote time: a talajon a számláló mindig feltöltődik, a levegőben fogy.
        if (_isGrounded)
        {
            _coyoteTimer = _coyoteTime;
        }
        else
        {
            _coyoteTimer -= Time.fixedDeltaTime;
        }

        // Lökés alatt nem nyúlunk a sebességhez: különben a futás azonnal felülírná a lökést.
        if (_controlLockTimer > 0f)
        {
            _controlLockTimer -= Time.fixedDeltaTime;
            _jumpCutRequested = false;
            return;
        }

        // Csak a vízszintes sebességet írjuk; a függőleges a gravitációé és az ugrásé.
        // Sebességet adunk meg (unit/másodperc), ezért itt nincs szorzás az eltelt idővel.
        // A futás a talajhoz képest értendő, ezért hozzáadjuk a talaj sebességét: a mozgó platform így viszi magával a hőst.
        float speed = _moveSpeed;

        if (_isGrounded)
        {
            // Két lassító van, és egyik sem tud a másikról: az íj és a guggolás. A szorzatukban mindkettő benne van.
            speed *= GroundSpeedFactor * _crouch.SpeedFactor;
        }

        _rigidbody.linearVelocityX = _moveInput * speed + _groundVelocity.x;

        // Ugrás: ha nemrég nyomták le a gombot, ÉS a hős talajon áll (vagy csak most lépett le róla),
        // ÉS van hely a feje fölött.
        if (_jumpBufferTimer > 0f && _coyoteTimer > 0f && _crouch.CanStand())
        {
            _rigidbody.linearVelocityY = _jumpVelocity;
            _isJumping = true;

            // Mindkét számlálót lenullázzuk, különben a következő lépésben a hős újra ugrana.
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;

            OnJumped();
        }

        if (_jumpCutRequested)
        {
            // Csak felfelé menet vágunk: lefelé a gomb elengedése ne lassítsa a zuhanást.
            if (_rigidbody.linearVelocityY > 0f)
            {
                _rigidbody.linearVelocityY *= _jumpCutMultiplier;
            }

            _jumpCutRequested = false;
            _isJumping = false;
        }
    }

    // Megnézi, talajon áll-e a hős, és ha igen, milyen gyorsan mozog alatta a talaj.
    private void CheckGround()
    {
        _isGrounded = false;

        // Milyen szilárd colliderek vannak a talp körüli téglalapban? (A pivot a talpnál van.)
        Physics2D.OverlapBox(transform.position, _groundCheckSize, 0f, _groundFilter, _groundHits);

        foreach (Collider2D ground in _groundHits)
        {
            Vector2 velocity = Vector2.zero;

            if (ground.attachedRigidbody != null)
            {
                // A test sebessége a talp alatti pontban: a lengő rönk forog, ezért a két vége másképp mozog, mint a közepe.
                velocity = ground.attachedRigidbody.GetPointVelocity(transform.position);
            }

            // Aki alulról éppen átugrik egy egyirányú platformon, annak a talpa beleér a platformba, de nem áll rajta.
            if (_rigidbody.linearVelocityY - velocity.y < _maxRisingSpeed)
            {
                _isGrounded = true;

                // A levegőben az utolsó érték marad érvényben: aki a platformról ugrik el, megtartja a lendületét.
                _groundVelocity = velocity;
                return;
            }
        }
    }

    // Az eseményt kiváltó metódusok. A ?. miatt akkor sincs hiba, ha senki nem iratkozott fel.
    private void OnJumped()
    {
        Jumped?.Invoke();
    }

    private void OnLanded()
    {
        Landed?.Invoke();
    }

    // A Scene nézetben megrajzolja a talajérzékelő téglalapot, ha a hős ki van jelölve.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position, _groundCheckSize);
    }
}
