using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A pálya kijárata: addig sötét, amíg a hős táskájában nincs meg az összes rúnaszilánk; az ívében látszik, hány hiányzik még.
/// Ha megvan, felizzik, és a hős érintésére elveszi a szilánkokat, elmenteti a hős adatait, majd betölti a következő jelenetet.
/// A Portal prefab gyökerére való (trigger collider, Pickup layer).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class ExitPortal : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A szilánk adatlapja (ItemData asset).")]
    [SerializeField] private ItemData _shard;

    [Tooltip("Ennyi szilánk nyitja a kaput (a GDD szerint 3).")]
    [SerializeField] private int _required = 3;

    [Tooltip("A következő jelenet neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _nextScene;

    [Tooltip("A kapu izzása: gyerekobjektum, amely csak nyitott kapunál látszik.")]
    [SerializeField] private GameObject _glow;

    [Tooltip("A szilánkok helye a kapu ívében: annyi világít, ahány szilánk megvan. Nyitott kapunál nem látszanak.")]
    [SerializeField] private SpriteRenderer[] _sockets;

    [Tooltip("A hiányzó szilánk színe: a kép sötét árnyéka marad a helyén.")]
    [SerializeField] private Color _emptyColor = new Color(0.25f, 0.25f, 0.3f, 0.9f);

    [Tooltip("Akkor szól, amikor a kapu kinyílik.")]
    [SerializeField] private AudioClip _readySound;

    [Tooltip("Akkor szól, amikor a hős zárt kapuba lép.")]
    [SerializeField] private AudioClip _closedSound;

    private Inventory _inventory;
    private AudioSource _source;
    private bool _isReady;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    /// <summary>A pálya PlayerBinder componente hívja, amikor a hős már a pályán van.</summary>
    public void Bind(GameObject player)
    {
        _inventory = player.GetComponent<Inventory>();
        _inventory.Changed += Inventory_Changed;
        Refresh();
    }

    private void OnDestroy()
    {
        if (_inventory != null)
        {
            _inventory.Changed -= Inventory_Changed;
        }
    }

    private void Inventory_Changed()
    {
        Refresh();
    }

    private void Refresh()
    {
        int count = _inventory.CountOf(_shard);
        bool ready = count >= _required;

        // A hang csak a változás pillanatában szól, nem minden frissítéskor.
        if (ready && !_isReady)
        {
            Play(_readySound);
        }

        _isReady = ready;
        _glow.SetActive(ready);

        for (int i = 0; i < _sockets.Length; i++)
        {
            _sockets[i].enabled = !ready;

            if (i < count)
            {
                _sockets[i].color = Color.white;
            }
            else
            {
                _sockets[i].color = _emptyColor;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isReady)
        {
            Play(_closedSound);
            return;
        }

        // A halott hős teste még beleeshet a kapuba: őt már nem engedjük tovább.
        if (other.TryGetComponent(out Health health) && health.IsDead)
        {
            return;
        }

        if (!other.TryGetComponent(out PlayerSession session))
        {
            return;
        }

        // A szilánkok a pályához tartoznak: a következőre nem visszük át őket.
        for (int i = 0; i < _required; i++)
        {
            _inventory.TryRemove(_shard);
        }

        session.Save();

        // Az ellenőrzőpont és a felvett tárgyak listája ehhez a pályához tartozott.
        LevelProgress.Clear();
        SceneManager.LoadScene(_nextScene);
    }

    private void Play(AudioClip clip)
    {
        if (clip != null)
        {
            _source.PlayOneShot(clip);
        }
    }
}
