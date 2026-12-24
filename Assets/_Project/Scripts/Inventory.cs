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

    private void OnChanged()
    {
        Changed?.Invoke();
    }
}
