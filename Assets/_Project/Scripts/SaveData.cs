using System;

/// <summary>
/// Egy mentett játék dokumentuma: minden, ami a folytatáshoz kell, egyetlen objektumban.
/// Csak adat: nincs benne művelet, és nem hivatkozik Unity-objektumra, ezért szöveggé alakítható.
/// </summary>
// A JsonUtility csak a [Serializable] osztályok mezőit látja, a tulajdonságokat nem:
// ezért vannak itt kivételesen nyilvános mezők.
[Serializable]
public class SaveData
{
    /// <summary>A dokumentum formátumának száma. Ha a formátum változik, ebből derül ki, mit kell átalakítani.</summary>
    public int Version;

    /// <summary>A jelenet neve, ahol a játék folytatódik.</summary>
    public string Scene;

    /// <summary>A pálya neve a játékosnak.</summary>
    public string LevelName;

    public float PlayTime;
    public int Coins;
    public int Embers;

    /// <summary>
    /// A táska rekeszei sorban; az üres rekesz ItemId mezője üres szöveg.
    /// Ha a tömb üres, a játékos még az első pályán tart, és nincs mit visszatölteni.
    /// </summary>
    public SavedSlot[] Slots = new SavedSlot[0];
}

/// <summary>Egy rekesz a mentésben: a tárgy azonosítója és a darabszám.</summary>
[Serializable]
public class SavedSlot
{
    public string ItemId = "";
    public int Count;
}
