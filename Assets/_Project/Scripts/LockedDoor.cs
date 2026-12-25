using UnityEngine;

/// <summary>
/// Zárt kapu: az Interact gombra elkér egy kulcsot annak a táskájából, aki megnyomta.
/// Ha megkapta, kikapcsolja a colliderét, és a megadott irányba elmozdul (a mintapályán a földbe süllyed).
/// Ha nincs kulcs, csak a zár zörög. A kulcs az első nyitáskor elfogy.
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(AudioSource))]
public class LockedDoor : MonoBehaviour, IInteractable
{
    [Tooltip("Ez a tárgy nyitja (ItemData asset).")]
    [SerializeField] private ItemData _key;

    [Tooltip("Nyitáskor ennyivel mozdul el a helyéről.")]
    [SerializeField] private Vector2 _openOffset = new Vector2(0f, -5f);

    [Tooltip("A nyílás sebessége, unit másodpercenként.")]
    [SerializeField] private float _openSpeed = 4f;

    [Tooltip("Nyitáskor szól.")]
    [SerializeField] private AudioClip _openSound;

    [Tooltip("Akkor szól, ha valaki kulcs nélkül próbálkozik.")]
    [SerializeField] private AudioClip _lockedSound;

    private Collider2D _collider;
    private AudioSource _source;
    private Vector3 _openPosition;
    private bool _isOpen;

    private void Awake()
    {
        _collider = GetComponent<Collider2D>();
        _source = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (!_isOpen)
        {
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _openPosition, _openSpeed * Time.deltaTime);
    }

    public void Interact(GameObject actor)
    {
        if (_isOpen)
        {
            return;
        }

        // A sorrend számít (18. fejezet): a TryRemove csak akkor fut le, ha van táska, és csak akkor vesz el kulcsot, ha van.
        if (!actor.TryGetComponent(out Inventory inventory) || !inventory.TryRemove(_key))
        {
            Play(_lockedSound);
            return;
        }

        _isOpen = true;
        _openPosition = transform.position + (Vector3)_openOffset;

        // A nyíló kapu már nem állja az utat.
        _collider.enabled = false;
        Play(_openSound);

        if (TryGetComponent(out LevelObject levelObject))
        {
            levelObject.MarkDone();
        }
    }

    public string GetPrompt(GameObject actor)
    {
        if (_isOpen)
        {
            return "";
        }

        if (actor.TryGetComponent(out Inventory inventory) && inventory.CountOf(_key) > 0)
        {
            return "Unlock";
        }

        return $"Locked. Needs: {_key.DisplayName}";
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
        {
            _source.PlayOneShot(clip);
        }
    }
}
