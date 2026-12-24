using Unity.Scripting.LifecycleManagement;

/// <summary>
/// A játékmenet megőrzött adatai: amit a hős az egyik pályáról a másikra visz (érmék, töltetek, a táska tartalma), és a játékidő.
/// Statikus osztály: nincs GameObjectje, nem tartozik egyik jelenethez sem, ezért a jelenet cseréje nem törli.
/// A pálya végén a PlayerSession tölti fel, a következő pálya elején ugyanő olvassa ki.
/// </summary>
// A statikus adat a Play mód leállítását is túlélné (a szerkesztő belépéskor alapértelmezés szerint nem tölti újra a kódot).
// Az attribútum arra kéri a Unityt, hogy minden indításkor állítsa alaphelyzetbe az osztály statikus tagjait;
// ehhez az osztálynak partial-nak kell lennie, mert a visszaállító kódot a fordító generálja mellé.
[AutoStaticsCleanup]
public static partial class GameSession
{
    /// <summary>Igaz, ha van megőrzött adat. Az első pálya első indításakor még nincs.</summary>
    public static bool HasData { get; private set; }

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
    }
}
