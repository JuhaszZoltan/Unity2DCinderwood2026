using UnityEngine;

/// <summary>
/// Híd a hős és a megőrzött adatok (GameSession) között. A pálya elején visszatölti, amit a hős az előző pályáról hozott,
/// és ha van ellenőrzőpont, oda teszi a hőst. A pálya végén (a kijárat kérésére) és az ellenőrzőpontnál elmenti, amije éppen van.
/// A hős GameObjectjére való.
/// </summary>
[RequireComponent(typeof(Inventory))]
[RequireComponent(typeof(Wallet))]
[RequireComponent(typeof(Embers))]
[RequireComponent(typeof(Health))]
public class PlayerSession : MonoBehaviour
{
    private Inventory _inventory;
    private Wallet _wallet;
    private Embers _embers;
    private Health _health;

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
        _wallet = GetComponent<Wallet>();
        _embers = GetComponent<Embers>();
        _health = GetComponent<Health>();
    }

    // Start, és nem Awake: addigra a többi component Awake metódusa biztosan lefutott (a táska rekeszei már léteznek).
    private void Start()
    {
        // A hős prefabján a normál játék élete áll; a választott nehézség ezt szorozza meg.
        _health.ScaleMaxHealth(GameSession.Difficulty.HealthScale);

        // Új próbálkozás kezdődik: ami az utolsó ellenőrzőpont óta történt, az nem történt meg.
        LevelProgress.Rollback();

        if (LevelProgress.HasCheckpoint)
        {
            transform.position = LevelProgress.CheckpointPosition;
        }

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
