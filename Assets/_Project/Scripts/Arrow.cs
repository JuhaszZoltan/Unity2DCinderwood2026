using UnityEngine;

/// <summary>
/// Egy kilőtt nyíl. Az irányát, a sebességét és az erejét kívülről kapja: aki létrehozta, az hívja meg a Launch metódusát.
/// Hat rá a gravitáció, ezért ívben repül, és mindig arra fordul, amerre halad.
/// Ha sebezhetőt talál el, megsebzi, és megszűnik. A falba, a földbe beleáll, és egy ideig ott marad.
/// A teljes erővel kilőtt nyilat a pajzs sem állítja meg.
/// Arra a GameObjectre való, amelyen Dynamic Rigidbody 2D és trigger módú collider van.
/// Hogy mivel ütközhet, azt a layere (PlayerAttack) és a Layer Collision Matrix dönti el.
/// </summary>
public class Arrow : MonoBehaviour
{
    [Tooltip("Ennyi másodperc után magától megszűnik, ha addig semmit sem talált el.")]
    [SerializeField] private float _lifetime = 4f;

    [Tooltip("A falba vagy földbe állt nyíl ennyi másodpercig látszik.")]
    [SerializeField] private float _stuckTime = 3f;

    [Tooltip("A becsapódás hangja.")]
    [SerializeField] private AudioClip _hitSound;

    [Tooltip("A hangot megszólaltató prefab (OneShotSound).")]
    [SerializeField] private OneShotSound _soundPrefab;

    private Rigidbody2D _body;
    private int _damage;
    private bool _isPiercing;

    // Igaz, ha a nyíl már eltalált valamit: onnantól nem fordul, és nem sebez újra.
    private bool _hasHit;

    // Awake, nem Start: a Launch hívásakor a Start még nem futott le, az Awake már igen.
    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Elindítja a nyilat.
    /// </summary>
    /// <param name="velocity">A kezdősebesség: az iránya és a nagysága is számít (unit/másodperc).</param>
    /// <param name="damage">Ennyi életpontot vesz le a találat.</param>
    /// <param name="isPiercing">Igaz, ha a pajzs sem állítja meg.</param>
    public void Launch(Vector2 velocity, int damage, bool isPiercing)
    {
        _damage = damage;
        _isPiercing = isPiercing;
        _body.linearVelocity = velocity;

        // Az első képkockán is jó irányba nézzen: a FixedUpdate csak később fut le.
        transform.rotation = Quaternion.Euler(0f, 0f, GetAngle());

        Destroy(gameObject, _lifetime);
    }

    private void FixedUpdate()
    {
        if (!_hasHit)
        {
            _body.MoveRotation(GetAngle());
        }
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
            Hit(other, target);
        }
        else
        {
            StickInto(other);
        }
    }

    private void Hit(Collider2D other, IDamageable target)
    {
        // A teljes erejű nyíl meg sem kérdezi, van-e pajzs.
        bool isBlocked = !_isPiercing
            && other.TryGetComponent(out IProjectileBlocker blocker)
            && blocker.TryBlock(transform.position);

        if (!isBlocked)
        {
            target.TakeDamage(_damage, transform.position);
            PlayHitSound();
        }

        Destroy(gameObject);
    }

    private void StickInto(Collider2D other)
    {
        // A fizika elengedi a nyilat: ott marad, ahol becsapódott, és többé semmivel nem ütközik.
        _body.simulated = false;

        // Ha a mozgó platformba állt bele, vele együtt mozogjon.
        transform.SetParent(other.transform);

        PlayHitSound();
        Destroy(gameObject, _stuckTime);
    }

    private void PlayHitSound()
    {
        OneShotSound sound = Instantiate(_soundPrefab, transform.position, Quaternion.identity);
        sound.Play(_hitSound);
    }

    // Hány fokkal tér el a repülés iránya a jobbra mutató iránytól: a nyíl képe jobbra néz.
    private float GetAngle()
    {
        return Vector2.SignedAngle(Vector2.right, _body.linearVelocity);
    }
}
