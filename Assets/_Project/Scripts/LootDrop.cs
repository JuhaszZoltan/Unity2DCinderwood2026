using UnityEngine;

/// <summary>
/// Zsákmány: amikor a GameObject életereje elfogy, a megadott eséllyel a listából véletlenül választott prefabokat
/// (felvehető tárgyat vagy érmét) hagy maga után. Ládára és ellenségre egyaránt való; egy GameObjecten több is
/// lehet belőle, mindegyik külön dönt. A Health Died eseményére iratkozik fel.
/// Az egyszeri zsákmányt (szilánk, kulcs) a pálya emlékezete tartja számon: amit a hős már megszerzett, az nem esik újra.
/// </summary>
[RequireComponent(typeof(Health))]
public class LootDrop : MonoBehaviour
{
    [Tooltip("Ekkora eséllyel hagy maga után valamit (0 = soha, 1 = mindig).")]
    [Range(0f, 1f)]
    [SerializeField] private float _chance = 0.5f;

    [Tooltip("Ezek közül választ véletlenül. Ami többször szerepel a listában, az gyakrabban esik.")]
    [SerializeField] private GameObject[] _drops;

    [Tooltip("Legalább ennyi darabot ad, ha ad.")]
    [SerializeField] private int _minCount = 1;

    [Tooltip("Legfeljebb ennyi darabot ad.")]
    [SerializeField] private int _maxCount = 1;

    [Tooltip("A zsákmány helye a GameObject pozíciójához képest.")]
    [SerializeField] private Vector2 _offset = new Vector2(0f, 0.5f);

    [Tooltip("Ha több darab esik, ekkora távolságra kerülnek egymástól egy sorban, hogy ne takarják egymást.")]
    [SerializeField] private float _spacing = 0.5f;

    [Tooltip("Egyszeri zsákmány (szilánk, kulcs): ha a hős már megszerezte, nem esik újra. Egy objektumon legfeljebb egy ilyen legyen, egy darabbal.")]
    [SerializeField] private bool _isUnique;

    private Health _health;
    private string _id;

    public bool IsUnique => _isUnique;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _id = LevelProgress.GetId(transform);
    }

    private void OnEnable()
    {
        _health.Died += Health_Died;
    }

    private void OnDisable()
    {
        _health.Died -= Health_Died;
    }

    private void Health_Died()
    {
        if (_isUnique && LevelProgress.IsDone(_id))
        {
            return;
        }

        // A Random.value a 0-t és az 1-et is adhatja. A > miatt az 1-es esély valóban mindig ad:
        // 1-nél nagyobb számot nem kaphatunk.
        if (_drops.Length == 0 || Random.value > GameSession.Difficulty.ScaleChance(_chance))
        {
            return;
        }

        // Egész számoknál a Random.Range felső határa már nem esik bele, ezért a + 1.
        int count = Random.Range(_minCount, _maxCount + 1);

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = _drops[Random.Range(0, _drops.Length)];

            // A darabok egy sorban állnak, a sor közepe a megadott hely: három darabnál a szorzó -1, 0 és 1,
            // kettőnél -0.5 és 0.5, egynél 0. A 2f fontos: egész osztással a két darab egymásra kerülne.
            float x = (i - (count - 1) / 2f) * _spacing;
            Vector2 position = (Vector2)transform.position + _offset + new Vector2(x, 0f);

            GameObject drop = Instantiate(prefab, position, Quaternion.identity);

            // A zsákmány a hordozója azonosítóját kapja: így tudja a pálya, hogy ami itt volt, azt már elvitték.
            if (_isUnique && drop.TryGetComponent(out LevelObject levelObject))
            {
                levelObject.Track(_id);
            }
        }
    }
}
