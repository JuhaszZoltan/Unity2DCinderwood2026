using UnityEngine;

/// <summary>
/// Híd a hős és a megőrzött adatok (GameSession) között. A pálya elején visszatölti, amit a hős az előző pályáról hozott,
/// a pálya végén (a kijárat kérésére) elmenti, amije éppen van. A hős GameObjectjére való.
/// </summary>
[RequireComponent(typeof(Inventory))]
[RequireComponent(typeof(Wallet))]
[RequireComponent(typeof(Embers))]
public class PlayerSession : MonoBehaviour
{
    private Inventory _inventory;
    private Wallet _wallet;
    private Embers _embers;

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
        _wallet = GetComponent<Wallet>();
        _embers = GetComponent<Embers>();
    }

    // Start, és nem Awake: addigra a többi component Awake metódusa biztosan lefutott (a táska rekeszei már léteznek).
    private void Start()
    {
        if (!GameSession.HasData)
        {
            return;
        }

        _wallet.Set(GameSession.Coins);
        _embers.Set(GameSession.Embers);
        _inventory.Restore(GameSession.Slots);
    }

    /// <summary>Elmenti a hős mostani érméit, tölteteit és a táskája másolatát.</summary>
    public void Save()
    {
        GameSession.Save(_wallet.Coins, _embers.CurrentEmbers, _inventory.CopySlots());
    }
}
