using System;
using UnityEngine;

/// <summary>
/// Táska: rekeszekben tárolja a hős tárgyait. Az egyforma tárgyak egy rekeszben gyűlnek (köteg),
/// amíg el nem érik a tárgy adatlapján megadott határt (Max Stack).
/// Ugyanaz a minta, mint a Health és a Mana: a script csak számon tart, és eseménnyel szól, ha változott;
/// hogy ez hol látszik (a HUD rekeszeiben), azt a feliratkozók döntik el. A hős GameObjectjére való.
/// </summary>
public class Inventory : MonoBehaviour
{
    [Tooltip("A rekeszek száma (a GDD szerint 8). Az első négy a HUD gyorssávján is látszik.")]
    [SerializeField] private int _size = 8;

    // Az üres rekesz értéke null.
    private ItemStack[] _slots;

    /// <summary>Minden változás után szól: felvételkor, használatkor, és amikor egy zár elkér egy kulcsot.</summary>
    public event Action Changed;

    /// <summary>Akkor szól, amikor a táskába új tárgy kerül. A mentés visszatöltésekor nem.</summary>
    public event Action<ItemData> ItemAdded;

    public int Size => _size;

    private void Awake()
    {
        _slots = new ItemStack[_size];
    }

    /// <summary>A megadott sorszámú rekesz tartalma, vagy null, ha a rekesz üres (vagy nincs ilyen sorszám).</summary>
    public ItemStack GetSlot(int index)
    {
        if (index < 0 || index >= _slots.Length)
        {
            return null;
        }

        return _slots[index];
    }

    /// <summary>
    /// Megpróbál betenni egy darabot a tárgyból. Ha a táska tele van, semmi nem változik, és hamisat ad vissza.
    /// </summary>
    public bool TryAdd(ItemData item)
    {
        // Először olyan köteget keresünk, amelyben már ez a tárgy van, és még fér bele.
        for (int i = 0; i < _slots.Length; i++)
        {
            ItemStack stack = _slots[i];

            if (stack != null && stack.Item == item && stack.Count < item.MaxStack)
            {
                stack.Count++;
                OnChanged();
                OnItemAdded(item);
                return true;
            }
        }

        // Ha ilyen nincs, az első üres rekeszben új köteg kezdődik.
        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] == null)
            {
                _slots[i] = new ItemStack(item, 1);
                OnChanged();
                OnItemAdded(item);
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Megpróbál kivenni egy darabot a megadott tárgyból, bármelyik rekeszben van. Ha nincs ilyen tárgy, hamisat ad vissza.
    /// </summary>
    public bool TryRemove(ItemData item)
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] != null && _slots[i].Item == item)
            {
                RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    /// <summary>Kivesz egy darabot a megadott rekeszből. Ha a köteg elfogyott, a rekesz kiürül.</summary>
    public void RemoveAt(int index)
    {
        ItemStack stack = GetSlot(index);

        if (stack == null)
        {
            return;
        }

        stack.Count--;

        if (stack.Count <= 0)
        {
            _slots[index] = null;
        }

        OnChanged();
    }

    /// <summary>Kicseréli két rekesz tartalmát. Üres rekesszel is működik: ilyenkor a köteg átköltözik.</summary>
    public void Swap(int first, int second)
    {
        ItemStack temporary = _slots[first];
        _slots[first] = _slots[second];
        _slots[second] = temporary;
        OnChanged();
    }

    /// <summary>Hány darab van a táskában a megadott tárgyból, az összes rekeszt együtt számolva.</summary>
    public int CountOf(ItemData item)
    {
        int count = 0;

        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] != null && _slots[i].Item == item)
            {
                count += _slots[i].Count;
            }
        }

        return count;
    }

    /// <summary>
    /// Másolatot ad a rekeszekről: új tömböt, benne új kötegekkel. Aki megkapja, annál a tartalom akkor sem változik,
    /// ha a táskába később bekerül vagy kikerül belőle valami.
    /// </summary>
    public ItemStack[] CopySlots()
    {
        ItemStack[] copy = new ItemStack[_slots.Length];

        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] != null)
            {
                copy[i] = new ItemStack(_slots[i].Item, _slots[i].Count);
            }
        }

        return copy;
    }

    /// <summary>
    /// A táska tartalmát a megadott rekeszekre cseréli. Itt is másolat készül: a kapott tömb kötegeihez a táska nem nyúl.
    /// </summary>
    public void Restore(ItemStack[] saved)
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i] = null;

            if (i < saved.Length && saved[i] != null)
            {
                _slots[i] = new ItemStack(saved[i].Item, saved[i].Count);
            }
        }

        OnChanged();
    }

    private void OnChanged()
    {
        Changed?.Invoke();
    }

    private void OnItemAdded(ItemData item)
    {
        ItemAdded?.Invoke(item);
    }
}
