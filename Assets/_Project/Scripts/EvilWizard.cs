using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A gonosz varázsló, a játék főellensége. Amíg a csata el nem kezdődik (Wake), nem látszik, és nem is sebezhető.
/// Utána egy forgatókönyvet ismétel: eltűnik, és máshol bukkan fel, vár, legyezőben lő, pihen.
/// Az életereje felénél gyorsabb lesz, több lövedéket szór, és egyszer segítséget hív.
/// A forgatókönyv egyetlen coroutine (Fight), a várakozásokkal együtt.
/// A sérülés és a halál jelzése az ősosztály (Enemy) dolga. Az EvilWizard GameObjectjére való.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class EvilWizard : Enemy
{
    [Header("Szakaszok")]
    [Tooltip("Az első szakasz számai: amíg az életereje a fele fölött van.")]
    [SerializeField] private BossPhase _firstPhase;

    [Tooltip("A második szakasz számai: az életereje felétől.")]
    [SerializeField] private BossPhase _secondPhase;

    [Header("Eltűnés")]
    [Tooltip("Ezeken a helyeken bukkanhat fel (üres objektumok a pályán, a talpa helyén).")]
    [SerializeField] private Transform[] _points;

    [Tooltip("Ennyi másodpercig nincs sehol.")]
    [SerializeField] private float _vanishTime = 0.3f;

    [Tooltip("A lámpája: eltűnéskor ezt is lekapcsoljuk.")]
    [SerializeField] private GameObject _light;

    [Tooltip("A felvillanás prefabja (TeleportFlash).")]
    [SerializeField] private GameObject _flashPrefab;

    [Tooltip("A felvillanás ennyi másodperc után szűnik meg.")]
    [SerializeField] private float _flashTime = 0.4f;

    [Tooltip("A felvillanás ennyivel van a talpa fölött.")]
    [SerializeField] private float _flashHeight = 1.2f;

    [Header("Lövés")]
    [Tooltip("A lövedék prefabja (DarkBolt).")]
    [SerializeField] private EnemyProjectile _boltPrefab;

    [Tooltip("Innen indul a lövedék, a talpához képest, ha jobbra néz.")]
    [SerializeField] private Vector2 _castOffset = new Vector2(1.6f, 1.6f);

    [Tooltip("Két szomszédos lövedék iránya között ennyi fok van.")]
    [SerializeField] private float _spread = 18f;

    [Tooltip("A mozdulat elindulása után ennyi másodperccel repül ki a lövedék.")]
    [SerializeField] private float _castDelay = 0.3f;

    [Tooltip("A mozdulat hátralévő része másodpercben.")]
    [SerializeField] private float _castRecovery = 0.5f;

    [Header("Segítség")]
    [Tooltip("Akit hív: ellenség prefab, Health componenttel (Goblin).")]
    [SerializeField] private Health _minionPrefab;

    [Tooltip("Ezeken a helyeken jelennek meg a segítők.")]
    [SerializeField] private Transform[] _minionPoints;

    [Header("Hangok")]
    [SerializeField] private AudioSource _source;
    [SerializeField] private AudioClip _teleportSound;
    [SerializeField] private AudioClip _castSound;

    private readonly List<Health> _minions = new List<Health>();

    private Collider2D _collider;
    private Collider2D _target;
    private int _pointIndex;
    private bool _isCasting;
    private bool _hasSummoned;

    protected override void Awake()
    {
        base.Awake();
        _collider = GetComponent<Collider2D>();
        SetVisible(false);
    }

    /// <summary>A csata kezdete: innentől a megadott célpontra (a hősre) vadászik.</summary>
    public void Wake(Collider2D target)
    {
        _target = target;
        StartCoroutine(Fight());
    }

    // A forgatókönyv. Addig ismétlődik, amíg a halál le nem állítja (ReactToDeath).
    private IEnumerator Fight()
    {
        while (true)
        {
            bool isSecondPhase = Health.CurrentHealth <= Health.MaxHealth / 2;
            BossPhase phase = _firstPhase;

            if (isSecondPhase)
            {
                phase = _secondPhase;
            }

            yield return Teleport();
            yield return new WaitForSeconds(ScaleRest(phase.Pause));

            if (isSecondPhase && !_hasSummoned)
            {
                yield return Summon();
            }

            yield return Cast(phase.BoltCount);
            yield return new WaitForSeconds(ScaleRest(phase.Rest));
        }
    }

    private IEnumerator Teleport()
    {
        Flash(transform.position);
        SetVisible(false);

        yield return new WaitForSeconds(_vanishTime);

        // A helyek körben állnak: legalább egyet, legfeljebb eggyel kevesebbet lépünk, mint ahány van.
        // Így mindegyik ugyanolyan eséllyel jön, csak az nem, ahol éppen állt.
        _pointIndex = (_pointIndex + Random.Range(1, _points.Length)) % _points.Length;
        transform.position = _points[_pointIndex].position;

        FaceTarget();
        SetVisible(true);
        Flash(transform.position);
        Play(_teleportSound);
    }

    private IEnumerator Cast(int boltCount)
    {
        FaceTarget();
        _isCasting = true;
        Animator.SetTrigger("Cast");

        yield return new WaitForSeconds(_castDelay);
        FireFan(boltCount);

        yield return new WaitForSeconds(_castRecovery);
        _isCasting = false;
    }

    private IEnumerator Summon()
    {
        _hasSummoned = true;
        _isCasting = true;
        Animator.SetTrigger("Summon");

        yield return new WaitForSeconds(_castDelay);

        foreach (Transform point in _minionPoints)
        {
            Flash(point.position);
            _minions.Add(Instantiate(_minionPrefab, point.position, Quaternion.identity));
        }

        Play(_teleportSound);

        yield return new WaitForSeconds(_castRecovery);
        _isCasting = false;
    }

    // A legyező: a középső lövedék a hős felé tart, a többi két oldalt, egyforma szögközökkel.
    private void FireFan(int count)
    {
        Vector2 origin = GetCastPoint();
        Vector2 aim = (Vector2)_target.bounds.center - origin;
        float firstAngle = -_spread * (count - 1) / 2f;

        for (int i = 0; i < count; i++)
        {
            // Egy Quaternion és egy vektor szorzata: az elforgatott vektor.
            Quaternion turn = Quaternion.Euler(0f, 0f, firstAngle + i * _spread);
            EnemyProjectile bolt = Instantiate(_boltPrefab, origin, Quaternion.identity);
            bolt.Launch(turn * aim);
        }

        Play(_castSound);
    }

    private Vector2 GetCastPoint()
    {
        Vector2 offset = _castOffset;

        if (SpriteRenderer.flipX)
        {
            offset.x = -offset.x;
        }

        return (Vector2)transform.position + offset;
    }

    private void FaceTarget()
    {
        SpriteRenderer.flipX = _target.bounds.center.x < transform.position.x;
    }

    // Amíg nem látszik, eltalálni sem lehet: a collidere is ki van kapcsolva.
    private void SetVisible(bool isVisible)
    {
        SpriteRenderer.enabled = isVisible;
        _collider.enabled = isVisible;
        _light.SetActive(isVisible);
    }

    private void Flash(Vector3 position)
    {
        GameObject flash = Instantiate(_flashPrefab, position + Vector3.up * _flashHeight, Quaternion.identity);
        Destroy(flash, _flashTime);
    }

    protected override void ReactToHit(Vector2 sourcePosition)
    {
        // Varázslás közben csak a színe jelzi a találatot: a mozdulatát nem szakítja félbe.
        if (!_isCasting)
        {
            base.ReactToHit(sourcePosition);
        }
    }

    protected override void ReactToDeath()
    {
        // A forgatókönyvet a halál szakítja félbe, bárhol tart: a belső coroutine-ok is megállnak.
        StopAllCoroutines();

        // A holttest ne nyelje el a tűzgolyókat.
        _collider.enabled = false;

        // Akit ő hívott, az vele együtt tűnik el. Akit a hős már legyőzött, annak a helyén null van.
        foreach (Health minion in _minions)
        {
            if (minion != null)
            {
                minion.Kill();
            }
        }
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
        {
            _source.PlayOneShot(clip);
        }
    }

    // Segédrajz a Scene nézetben: lila gömb mutatja, honnan indul a lövedék.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere((Vector2)transform.position + _castOffset, 0.2f);
    }
}
