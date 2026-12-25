using UnityEngine;

/// <summary>
/// Egy ellenség lövedéke (a gomba spórája, a gonosz varázsló sötét lövedéke). Az irányát kívülről kapja:
/// aki létrehozta, az hívja meg a Launch metódusát.
/// Egyenesen repül, amíg el nem talál valamit, vagy le nem jár az ideje.
/// Találatkor megsebzi, amit eltalált (ha az sebezhető), megáll, lejátssza a szétpukkanását, és megszűnik.
/// Arra a GameObjectre való, amelyen Kinematic Rigidbody 2D, trigger módú collider és Animator van.
/// Hogy mivel ütközhet, azt a layere (EnemyAttack) és a Layer Collision Matrix dönti el.
/// </summary>
public class EnemyProjectile : MonoBehaviour
{
    [Tooltip("Repülési sebesség unit/másodpercben (a GDD szerint a spóráé 6).")]
    [SerializeField] private float _speed = 6f;

    [Tooltip("Ennyi másodperc után magától megszűnik, ha addig semmit sem talált el.")]
    [SerializeField] private float _lifetime = 4f;

    [Tooltip("Ennyi életpontot vesz le a találat (a GDD szerint a spóráé 2).")]
    [SerializeField] private int _damage = 2;

    [Tooltip("A szétpukkanás hossza másodpercben: a prefab Burst clipjének hossza.")]
    [SerializeField] private float _burstTime = 0.33f;

    private Rigidbody2D _body;
    private Animator _animator;

    // Igaz, ha a lövedék már eltalált valamit: a szétpukkanó lövedék nem sebez újra.
    private bool _hasHit;

    // Awake, nem Start: a Launch hívásakor a Start még nem futott le, az Awake már igen.
    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Elindítja a lövedéket a megadott irányba, és arra is fordítja. Az irányvektor hossza nem számít.
    /// </summary>
    public void Launch(Vector2 direction)
    {
        // A normalized ugyanabba az irányba mutat, de a hossza 1: így a sebesség mindig _speed,
        // akár közel, akár messze van a célpont.
        _body.linearVelocity = direction.normalized * _speed;

        // A képe jobbra néz: annyi fokkal fordítjuk el, amennyi a jobbra mutató vektor és az irány között van.
        float angle = Vector2.SignedAngle(Vector2.right, direction);
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Időzített megszüntetés: ha a lövedék semmit sem talál el, ne repüljön a végtelenbe.
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasHit)
        {
            return;
        }

        // Az egyirányú platform a hősnek átjárható, legyen az a lövedéknek is: így nem lehet mögé bújni.
        if (other.usedByEffector)
        {
            return;
        }

        _hasHit = true;

        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage, transform.position);
        }

        // Megáll, szétpukkan, és amikor a mozdulat véget ért, megszűnik.
        _body.linearVelocity = Vector2.zero;
        _animator.SetTrigger("Burst");
        Destroy(gameObject, _burstTime);
    }
}
