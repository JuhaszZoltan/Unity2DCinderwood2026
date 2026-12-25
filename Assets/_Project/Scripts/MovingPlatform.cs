using UnityEngine;

/// <summary>
/// Két pont között ingázó platform. A Rigidbody 2D sebességét állítja (Kinematic test), nem a Transformot:
/// így a fizika tud a mozgásról, és a hős ki tudja olvasni, milyen gyors alatta a talaj.
/// A Ground layeren legyen, hogy a hős állhasson rajta.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("Az út másik vége a kiinduló helyhez képest, unitban. (5, 0): öt unittal jobbra.")]
    [SerializeField] private Vector2 _travel = new Vector2(5f, 0f);

    [Tooltip("Sebesség unit/másodpercben.")]
    [SerializeField] private float _speed = 2f;

    [Tooltip("Ennyi másodpercet vár a két végén.")]
    [SerializeField] private float _waitTime = 0.5f;

    private Rigidbody2D _rigidbody;
    private Vector2 _start;
    private Vector2 _target;
    private float _waitTimer;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _start = _rigidbody.position;
        _target = _start + _travel;
    }

    private void FixedUpdate()
    {
        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.fixedDeltaTime;
            _rigidbody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toTarget = _target - _rigidbody.position;
        float step = _speed * Time.fixedDeltaTime;

        if (toTarget.magnitude > step)
        {
            _rigidbody.linearVelocity = toTarget.normalized * _speed;
            return;
        }

        // Az utolsó lépés rövidebb: pontosan akkora sebesség kell, amellyel odaér. Aztán vár, és visszafordul.
        _rigidbody.linearVelocity = toTarget / Time.fixedDeltaTime;
        _waitTimer = _waitTime;

        if (_target == _start)
        {
            _target = _start + _travel;
        }
        else
        {
            _target = _start;
        }
    }

    // A Scene nézetben megrajzolja az utat, ha a platform ki van jelölve.
    private void OnDrawGizmosSelected()
    {
        Vector3 start = transform.position;

        // Játék közben a platform már elmozdult, ezért a megjegyzett kezdőpontból rajzolunk.
        if (Application.isPlaying)
        {
            start = _start;
        }

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(start, start + (Vector3)_travel);
        Gizmos.DrawWireSphere(start + (Vector3)_travel, 0.2f);
    }
}
