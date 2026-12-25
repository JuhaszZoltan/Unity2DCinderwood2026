using System;
using UnityEngine;

/// <summary>
/// Egy mentett játék dokumentuma: minden, ami a folytatáshoz kell, egyetlen objektumban.
/// Csak adat: nincs benne művelet, és nem hivatkozik GameObjectre vagy assetre, ezért szöveggé alakítható.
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

    /// <summary>A hős azonosítója. A régi mentésekben nincs benne: ilyenkor üres marad.</summary>
    public string HeroId = "";

    /// <summary>A nehézségi szint azonosítója. A régi mentésekben nincs benne: ilyenkor üres marad.</summary>
    public string DifficultyId = "";

    public float PlayTime;
    public int Coins;
    public int Embers;

    /// <summary>
    /// A táska rekeszei sorban; az üres rekesz ItemId mezője üres szöveg.
    /// Ha a tömb üres, a játékos még az első pályán tart, és nincs mit visszatölteni.
    /// </summary>
    public SavedSlot[] Slots = new SavedSlot[0];

    /// <summary>Igaz, ha a hős nem a pálya elejéről, hanem egy ellenőrzőponttól folytatja. A 2. formátum óta.</summary>
    public bool HasCheckpoint;

    public Vector2 CheckpointPosition;

    /// <summary>Az ellenőrzőpontig felvett, összetört, kinyitott tárgyak azonosítói. A 2. formátum óta.</summary>
    public string[] Done = new string[0];
}

/// <summary>Egy rekesz a mentésben: a tárgy azonosítója és a darabszám.</summary>
[Serializable]
public class SavedSlot
{
    public string ItemId = "";
    public int Count;
}
