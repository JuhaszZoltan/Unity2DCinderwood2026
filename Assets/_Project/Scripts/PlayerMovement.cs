using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A hős vízszintes mozgása. A Move akció alapján beállítja a Rigidbody 2D vízszintes sebességét,
/// a hőst a haladás irányába fordítja, és a tényleges sebességet átadja az Animator Speed paraméterének.
/// Arra a GameObjectre való, amelyen a Rigidbody 2D, a Sprite Renderer és az Animator van.
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Futási sebesség unit/másodpercben (a GDD szerint 7).")]
    [SerializeField] private float _moveSpeed = 7f;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private InputAction _moveAction;

    // A játékos szándéka: -1 (balra), 0 (áll) vagy 1 (jobbra). Az Update írja, a FixedUpdate olvassa.
    private float _moveInput;

    private void Awake()
    {
        // Mindent egyszer keresünk meg, nem képkockánként.
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _moveAction = InputSystem.actions.FindAction("Move");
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
        _animator.SetFloat("Speed", Mathf.Abs(_rigidbody.linearVelocityX));
    }

    // A Rigidbody 2D-t a fizika ütemében mozgatjuk.
    private void FixedUpdate()
    {
        // Csak a vízszintes sebességet írjuk; a függőleges a gravitációé (és később az ugrásé).
        // Sebességet adunk meg (unit/másodperc), ezért itt nincs szorzás az eltelt idővel.
        _rigidbody.linearVelocityX = _moveInput * _moveSpeed;
    }
}
