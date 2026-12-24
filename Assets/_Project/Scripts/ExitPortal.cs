using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A pálya kijárata: addig sötét, amíg a hős táskájában nincs meg az összes rúnaszilánk.
/// Ha megvan, felizzik, és a hős érintésére elveszi a szilánkokat, elmenteti a hős adatait, majd betölti a következő jelenetet.
/// A Portal prefab gyökerére való (trigger collider, Pickup layer).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class ExitPortal : MonoBehaviour
{
    [Tooltip("A hős táskája: ebből látja a kapu, hány szilánk van meg.")]
    [SerializeField] private Inventory _inventory;

    [Tooltip("A szilánk adatlapja (ItemData asset).")]
    [SerializeField] private ItemData _shard;

    [Tooltip("Ennyi szilánk nyitja a kaput (a GDD szerint 3).")]
    [SerializeField] private int _required = 3;

    [Tooltip("A következő jelenet neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _nextScene;

    [Tooltip("A kapu izzása: gyerekobjektum, amely csak nyitott kapunál látszik.")]
    [SerializeField] private GameObject _glow;

    [Tooltip("Akkor szól, amikor a kapu kinyílik.")]
    [SerializeField] private AudioClip _readySound;

    private AudioSource _source;
    private bool _isReady;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _inventory.Changed += Inventory_Changed;
    }

    private void OnDisable()
    {
        _inventory.Changed -= Inventory_Changed;
    }

    private void Start()
    {
        Refresh();
    }

    private void Inventory_Changed()
    {
        Refresh();
    }

    private void Refresh()
    {
        bool ready = _inventory.CountOf(_shard) >= _required;

        // A hang csak a változás pillanatában szól, nem minden frissítéskor.
        if (ready && !_isReady && _readySound != null)
        {
            _source.PlayOneShot(_readySound);
        }

        _isReady = ready;
        _glow.SetActive(ready);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isReady)
        {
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
        SceneManager.LoadScene(_nextScene);
    }
}
