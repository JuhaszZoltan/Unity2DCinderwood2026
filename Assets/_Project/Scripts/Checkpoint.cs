using UnityEngine;

/// <summary>
/// Ellenőrzőpont: sötét parázstartó, amely a hős első érintésére kigyullad, teljesen meggyógyítja, és elmenti a játékot.
/// Halál után, és a mentés betöltésekor a hős innen folytatja.
/// A Checkpoint prefab gyökerére való (trigger collider, Pickup layer).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(AudioSource))]
public class Checkpoint : MonoBehaviour
{
    [Tooltip("Ez a component írja ki a mentést (a pálya Level objektumán van).")]
    [SerializeField] private Autosave _autosave;

    [Tooltip("Az égő parázstartó képe.")]
    [SerializeField] private Sprite _litSprite;

    [Tooltip("Ezek a gyerekobjektumok kapcsolódnak be, amikor kigyullad (láng, lámpa).")]
    [SerializeField] private GameObject[] _fire;

    private SpriteRenderer _spriteRenderer;
    private AudioSource _source;
    private string _id;
    private bool _isLit;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _source = GetComponent<AudioSource>();
        _id = LevelProgress.GetId(transform);

        // Mentés nélkül a tűz látszólag jól működne, és a hiba csak másnap derülne ki. Inkább szóljon rögtön.
        if (_autosave == null)
        {
            Debug.LogError("A Checkpoint Autosave mezője üres: a tűz nem tudja kiírni a mentést.", this);
        }

        // Amelyik tűz az utolsó próbálkozásban már égett, az most is ég.
        if (LevelProgress.IsDone(_id))
        {
            LightUp();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_isLit || !other.TryGetComponent(out PlayerSession session))
        {
            return;
        }

        // A halott hős teste még idecsúszhat: neki már nem gyullad ki.
        Health health = session.GetComponent<Health>();

        if (health.IsDead)
        {
            return;
        }

        LightUp();
        _source.Play();
        health.TryHeal(health.MaxHealth);

        // A sorrend számít: a mentés csak azt írhatja ki, ami már véglegesítve van.
        LevelProgress.MarkDone(_id);
        LevelProgress.Commit(transform.position);
        session.Save();
        _autosave.Save();
    }

    private void LightUp()
    {
        _isLit = true;
        _spriteRenderer.sprite = _litSprite;

        foreach (GameObject part in _fire)
        {
            part.SetActive(true);
        }
    }
}
