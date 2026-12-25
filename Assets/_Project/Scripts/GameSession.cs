using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>
/// A játékmenet megőrzött adatai: amit a hős az egyik pályáról a másikra visz (érmék, töltetek, a táska tartalma), a hős, a nehézség és a játékidő.
/// Statikus osztály: nincs GameObjectje, nem tartozik egyik jelenethez sem, ezért a jelenet cseréje nem törli.
/// A pálya végén a PlayerSession tölti fel, a következő pálya elején ugyanő olvassa ki.
/// Mentéskor ebből készül a dokumentum (SaveData), betöltéskor abból töltődik fel.
/// </summary>
// A statikus adat a Play mód leállítását is túlélné (a szerkesztő belépéskor alapértelmezés szerint nem tölti újra a kódot).
// Az attribútum arra kéri a Unityt, hogy minden indításkor állítsa alaphelyzetbe az osztály statikus tagjait;
// ehhez az osztálynak partial-nak kell lennie, mert a visszaállító kódot a fordító generálja mellé.
[AutoStaticsCleanup]
public static partial class GameSession
{
    /// <summary>Ez a szám jelenti, hogy a játékhoz nem tartozik mentés (a pályát közvetlenül indítottuk a szerkesztőben).</summary>
    public const int NoSlot = 0;

    /// <summary>Melyik mentésbe írunk (1, 2, 3), vagy NoSlot. A főmenü állítja be.</summary>
    public static int SaveSlot { get; private set; }

    /// <summary>Igaz, ha van megőrzött adat. Az első pálya első indításakor még nincs.</summary>
    public static bool HasData { get; private set; }

    /// <summary>A kiválasztott hős. Null, ha a pályát a menü nélkül indítottuk: ilyenkor a HeroSpawner dönt.</summary>
    public static HeroData Hero { get; private set; }

    /// <summary>
    /// A játék nehézsége. Soha nem null: ha a pályát a menü nélkül indítottuk, egy frissen létrehozott adatlap a válasz,
    /// amelynek minden szorzója 1.
    /// </summary>
    public static DifficultyData Difficulty
    {
        get
        {
            if (_difficulty == null)
            {
                _difficulty = ScriptableObject.CreateInstance<DifficultyData>();
            }

            return _difficulty;
        }
    }

    private static DifficultyData _difficulty;

    public static int Coins { get; private set; }

    public static int Embers { get; private set; }

    public static ItemStack[] Slots { get; private set; }

    /// <summary>A játékkal töltött idő másodpercben, a szünetek nélkül. A GameFlow növeli.</summary>
    public static float PlayTime { get; private set; }

    public static void Save(int coins, int embers, ItemStack[] slots)
    {
        Coins = coins;
        Embers = embers;
        Slots = slots;
        HasData = true;
    }

    /// <summary>Tiszta lappal indul, és megjegyzi, melyik mentésbe írjon, melyik hőssel és milyen nehézségen játszunk.</summary>
    public static void StartNew(int saveSlot, HeroData hero, DifficultyData difficulty)
    {
        Clear();
        SaveSlot = saveSlot;
        Hero = hero;
        _difficulty = difficulty;
    }

    /// <summary>Egy beolvasott mentésből tölti fel a munkamenetet.</summary>
    public static void Load(int saveSlot, SaveData data, ItemCatalog catalog, HeroCatalog heroCatalog,
        DifficultyCatalog difficultyCatalog)
    {
        Clear();
        SaveSlot = saveSlot;
        PlayTime = data.PlayTime;
        Hero = heroCatalog.Find(data.HeroId);
        _difficulty = difficultyCatalog.Find(data.DifficultyId);
        LevelProgress.ReadFrom(data);

        // Az első pálya elején készült mentésben még nincs megőrzött táska: a hős ugyanúgy indul, mint új játéknál.
        if (data.Slots.Length == 0)
        {
            return;
        }

        ItemStack[] slots = new ItemStack[data.Slots.Length];

        for (int i = 0; i < slots.Length; i++)
        {
            ItemData item = catalog.Find(data.Slots[i].ItemId);

            // Az üres rekeszben nulla darab van; ismeretlen tárgyból is üres rekesz lesz.
            if (item != null && data.Slots[i].Count > 0)
            {
                slots[i] = new ItemStack(item, data.Slots[i].Count);
            }
        }

        Save(data.Coins, data.Embers, slots);
    }

    /// <summary>Dokumentumot készít a munkamenetből.</summary>
    public static SaveData ToSaveData(string scene, string levelName)
    {
        SaveData data = new SaveData();
        data.Scene = scene;
        data.LevelName = levelName;
        data.PlayTime = PlayTime;
        data.Coins = Coins;
        data.Embers = Embers;

        if (Hero != null)
        {
            data.HeroId = Hero.Id;
        }

        data.DifficultyId = Difficulty.Id;
        LevelProgress.WriteTo(data);

        // Új játék elején még nincs megőrzött táska.
        if (Slots != null)
        {
            data.Slots = new SavedSlot[Slots.Length];

            for (int i = 0; i < Slots.Length; i++)
            {
                data.Slots[i] = new SavedSlot();

                if (Slots[i] != null)
                {
                    data.Slots[i].ItemId = Slots[i].Item.Id;
                    data.Slots[i].Count = Slots[i].Count;
                }
            }
        }

        return data;
    }

    /// <summary>Percre és másodpercre bontva írja ki az időt: 3 perc 7 másodperc így 03:07.</summary>
    public static string FormatTime(float time)
    {
        int totalSeconds = Mathf.FloorToInt(time);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    public static void AddPlayTime(float seconds)
    {
        PlayTime += seconds;
    }

    public static void Clear()
    {
        Coins = 0;
        Embers = 0;
        Slots = null;
        PlayTime = 0f;
        HasData = false;
        SaveSlot = NoSlot;
        LevelProgress.Clear();
        Hero = null;
        _difficulty = null;
    }
}
