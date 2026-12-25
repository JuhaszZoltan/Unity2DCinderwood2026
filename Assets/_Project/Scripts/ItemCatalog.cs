using UnityEngine;

/// <summary>
/// A játék összes tárgyának listája. A mentett fájlban csak a tárgyak azonosítója áll; ebből a listából derül ki,
/// melyik adatlap tartozik hozzá. A játékban egy van belőle (Items/ItemCatalog).
/// </summary>
[CreateAssetMenu(fileName = "ItemCatalog", menuName = "Cinderwood/Item Catalog")]
public class ItemCatalog : ScriptableObject
{
    [Tooltip("A játék minden tárgya. Új tárgynál ide is fel kell venni, különben a mentésből nem tölthető vissza.")]
    [SerializeField] private ItemData[] _items;

    /// <summary>Megkeresi a tárgyat az azonosítója alapján. Ha nincs ilyen, null a válasz.</summary>
    public ItemData Find(string id)
    {
        foreach (ItemData item in _items)
        {
            if (item.Id == id)
            {
                return item;
            }
        }

        return null;
    }
}
