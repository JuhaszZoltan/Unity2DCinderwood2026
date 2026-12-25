using UnityEngine;

/// <summary>
/// A hős tűzgolyója. Amikor létrejön, elindul arra, amerre a saját jobb oldala (transform.right) néz,
/// és egyenesen repül, amíg el nem talál valamit, vagy le nem jár az ideje.
/// Találatkor megsebzi, amit eltalált (ha az sebezhető, és nem állítja meg pajzs), a helyén létrehozza a lobbanás effektjét, és megszűnik.
/// Arra a GameObjectre való, amelyen Kinematic Rigidbody 2D és trigger módú collider van.
/// Hogy mivel ütközhet, azt a layere (PlayerAttack) és a Layer Collision Matrix dönti el.
/// </summary>
public class Firebolt : MonoBehaviour
{
    [Tooltip("Repülési sebesség unit/másodpercben (a GDD szerint 14).")]
    [SerializeField] private float _speed = 14f;

    [Tooltip("Ennyi másodperc után magától megszűnik, ha addig semmit sem talált el.")]
    [SerializeField] private float _lifetime = 2f;

    [Tooltip("Ennyi életpontot vesz le a találat (a GDD szerint 3).")]
    [SerializeField] private int _damage = 3;

    [Tooltip("A találat helyén létrehozott effekt prefabja (FireboltExplosion).")]
    [SerializeField] private GameObject _explosionPrefab;

    // Igaz, ha a tűzgolyó már eltalált valamit. Lásd az OnTriggerEnter2D megjegyzését.
    private bool _hasHit;

    private void Start()
    {
        // A sebességet egyszer állítjuk be; a Kinematic testet utána a fizika viszi egyenletesen.
        // A transform.right az objektum saját jobb iránya: ha a tűzgolyót 180 fokkal elforgatva
        // hozzuk létre, ez balra mutat.
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.linearVelocity = transform.right * _speed;

        // Időzített megszüntetés: ha a tűzgolyó semmit sem talál el, ne repüljön a végtelenbe.
        Destroy(gameObject, _lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // A Destroy nem azonnal hat, csak a képkocka végén. Ha a tűzgolyó ugyanabban a fizikai
        // lépésben két collidert is érint, ez a metódus kétszer fut le: a második hívást eldobjuk.
        if (_hasHit)
        {
            return;
        }

        _hasHit = true;

        // Előbb megkérdezzük, megállít-e valami (pajzs). Ha nem, és a célpont sebezhető, megsebezzük.
        // Hogy láda, ellenség vagy más, az itt nem számít.
        bool isBlocked = other.TryGetComponent(out IProjectileBlocker blocker) && blocker.TryBlock(transform.position);

        if (!isBlocked && other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage, transform.position);
        }

        Instantiate(_explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
