using UnityEngine;

/// <summary>
/// A spóragomba lövedéke. Az irányát kívülről kapja: aki létrehozta, az hívja meg a Launch metódusát.
/// Egyenesen repül, amíg el nem talál valamit, vagy le nem jár az ideje.
/// Találatkor megsebzi, amit eltalált (ha az sebezhető), megáll, lejátssza a szétpukkanását, és megszűnik.
/// Arra a GameObjectre való, amelyen Kinematic Rigidbody 2D, trigger módú collider és Animator van.
/// Hogy mivel ütközhet, azt a layere (EnemyAttack) és a Layer Collision Matrix dönti el.
/// </summary>
public class Spore : MonoBehaviour
{
    [Tooltip("Repülési sebesség unit/másodpercben (a GDD szerint 6).")]
    [SerializeField] private float _speed = 6f;

    [Tooltip("Ennyi másodperc után magától megszűnik, ha addig semmit sem talált el.")]
    [SerializeField] private float _lifetime = 4f;

    [Tooltip("Ennyi életpontot vesz le a találat (a GDD szerint 2).")]
    [SerializeField] private int _damage = 2;

    [Tooltip("A szétpukkanás hossza másodpercben: a Spore_Burst clip hossza.")]
    [SerializeField] private float _burstTime = 0.33f;

    private Rigidbody2D _body;
    private Animator _animator;

    // Igaz, ha a spóra már eltalált valamit: a szétpukkanó spóra nem sebez újra.
    private bool _hasHit;

    // Awake, nem Start: a Launch hívásakor a Start még nem futott le, az Awake már igen.
    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    /// <summary>
    /// Elindítja a spórát a megadott irányba. Az irányvektor hossza nem számít.
    /// </summary>
    public void Launch(Vector2 direction)
    {
        // A normalized ugyanabba az irányba mutat, de a hossza 1: így a sebesség mindig _speed,
        // akár közel, akár messze van a célpont.
        _body.linearVelocity = direction.normalized * _speed;

        // Időzített megszüntetés: ha a spóra semmit sem talál el, ne repüljön a végtelenbe.
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasHit)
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
