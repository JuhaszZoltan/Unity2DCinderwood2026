using UnityEngine;

/// <summary>
/// Egy tárgyfajta adatlapja: név, kép, fajta, és hogy mit ad, ha elhasználják.
/// Nem component, hanem asset: a Project ablakban él (Create > Cinderwood > Item), jelenetben nincs belőle példány.
/// Minden felvehető tárgy, a táska és a HUD ugyanarra az egy adatlapra hivatkozik,
/// ezért ha itt átírsz egy számot, az a játékban mindenhol megváltozik.
/// </summary>
[CreateAssetMenu(fileName = "NewItem", menuName = "Cinderwood/Item")]
public class ItemData : ScriptableObject
{
    [Tooltip("Állandó azonosító: a mentett játék ezzel hivatkozik a tárgyra. Soha ne írd át, a régi mentések ezt keresik.")]
    [SerializeField] private string _id;

    [Tooltip("A tárgy neve, ahogy a játékos látja.")]
    [SerializeField] private string _displayName;

    [Tooltip("Egy-két mondat a tárgyról: a táskapanel mutatja a kijelölt rekesz mellett.")]
    [TextArea(2, 4)]
    [SerializeField] private string _description;

    [Tooltip("A tárgy képe: ez látszik a pályán és a HUD rekeszében is.")]
    [SerializeField] private Sprite _icon;

    [Tooltip("A tárgy fajtája: Consumable (elhasználható), Key (kulcs) vagy Quest (küldetéstárgy).")]
    [SerializeField] private ItemType _type;

    [Tooltip("Ennyi fér belőle egy rekeszbe (a GDD hangolótáblája szerint).")]
    [SerializeField] private int _maxStack = 1;

    [Tooltip("Elhasználva ennyi életpontot ad vissza. 0: nem gyógyít.")]
    [SerializeField] private int _healthRestored;

    [Tooltip("Elhasználva ennyi manát ad vissza. 0: nem ad manát.")]
    [SerializeField] private int _manaRestored;

    public string Id => _id;
    public string DisplayName => _displayName;
    public string Description => _description;
    public Sprite Icon => _icon;
    public ItemType Type => _type;
    public int MaxStack => _maxStack;
    public int HealthRestored => _healthRestored;
    public int ManaRestored => _manaRestored;
}
