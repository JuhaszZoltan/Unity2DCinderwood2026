using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Tárgyhasználat: a gyorssáv gombjaira (Item1 ... Item4 akció) elhasználja a táska megfelelő rekeszének egy darabját.
/// Csak az elhasználható (Consumable) tárgyakra hat, és csak akkor, ha a tárgynak van mit adnia:
/// teli élettel és teli manával a bájital a táskában marad. A hős GameObjectjére való.
/// </summary>
[RequireComponent(typeof(Inventory))]
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Mana))]
[RequireComponent(typeof(AudioSource))]
public class PlayerItems : MonoBehaviour
{
    [Tooltip("Ennyi rekeszhez tartozik gomb. Az akciók neve: Item1, Item2, ...")]
    [SerializeField] private int _quickSlots = 4;

    [Tooltip("Akkor szól, amikor a hős elhasznál egy tárgyat.")]
    [SerializeField] private AudioClip _useSound;

    private Inventory _inventory;
    private Health _health;
    private Mana _mana;
    private AudioSource _source;
    private InputAction[] _itemActions;

    /// <summary>Az első ennyi rekesz van a gyorssávon.</summary>
    public int QuickSlots => _quickSlots;

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
        _health = GetComponent<Health>();
        _mana = GetComponent<Mana>();
        _source = GetComponent<AudioSource>();

        _itemActions = new InputAction[_quickSlots];

        for (int i = 0; i < _itemActions.Length; i++)
        {
            // A rekeszek sorszáma 0-tól indul, a gomboké 1-től.
            _itemActions[i] = InputSystem.actions.FindAction("Item" + (i + 1));
        }
    }

    private void Update()
    {
        for (int i = 0; i < _itemActions.Length; i++)
        {
            if (_itemActions[i].WasPressedThisFrame())
            {
                TryUse(i);
            }
        }
    }

    /// <summary>
    /// Megpróbál elhasználni egy darabot a megadott rekeszből. Hamisat ad vissza, ha a rekesz üres, a tárgy nem használható el,
    /// vagy most semmit nem adna (teli az élet, teli a mana). A gyorssáv gombjai és a táskapanel is ezt hívja.
    /// </summary>
    public bool TryUse(int index)
    {
        ItemStack stack = _inventory.GetSlot(index);

        if (stack == null || stack.Item.Type != ItemType.Consumable)
        {
            return false;
        }

        ItemData item = stack.Item;

        // Mindkét hatást külön sorban próbáljuk meg: ha egy feltételbe írnánk őket a || jellel,
        // a rövidzár miatt a második akkor már nem futna le, amikor az első sikerült.
        bool healed = item.HealthRestored > 0 && _health.TryHeal(item.HealthRestored);
        bool restored = item.ManaRestored > 0 && _mana.TryRestore(item.ManaRestored);

        // Ha a tárgy semmit nem adott volna (teli az élet, teli a mana), nem fogy el.
        if (!healed && !restored)
        {
            return false;
        }

        _inventory.RemoveAt(index);

        if (_useSound != null)
        {
            _source.PlayOneShot(_useSound);
        }

        return true;
    }
}
