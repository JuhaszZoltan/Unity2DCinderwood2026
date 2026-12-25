using System;
using System.IO;
using UnityEngine;

/// <summary>
/// A mentett játékok tára: minden mentés egy dokumentum, minden dokumentum egy JSON-fájl a gép saját adatmappájában.
/// Csak a fájlokhoz ért: hogy mi van a dokumentumban, azt a GameSession tudja.
/// </summary>
public static class SaveStore
{
    /// <summary>A dokumentum formátumának mostani száma. 2: ellenőrzőpont. A régi (1.) mentés is olvasható.</summary>
    public const int CurrentVersion = 2;

    public static bool Exists(int slot)
    {
        return File.Exists(GetPath(slot));
    }

    /// <summary>Kiírja a dokumentumot. Ha a kiírás közben elszáll a játék, a régi mentés épségben marad.</summary>
    public static void Save(int slot, SaveData data)
    {
        data.Version = CurrentVersion;
        string json = JsonUtility.ToJson(data, true);
        string path = GetPath(slot);
        string temporaryPath = path + ".tmp";

        Directory.CreateDirectory(GetFolder());

        // Előbb egy másik fájlba írunk, és csak a kész fájlt tesszük a régi helyére.
        File.WriteAllText(temporaryPath, json);

        if (File.Exists(path))
        {
            File.Replace(temporaryPath, path, null);
        }
        else
        {
            File.Move(temporaryPath, path);
        }
    }

    /// <summary>Beolvassa a dokumentumot. Hamisat ad vissza, ha nincs ilyen, vagy nem olvasható.</summary>
    public static bool TryLoad(int slot, out SaveData data)
    {
        data = null;

        if (!Exists(slot))
        {
            return false;
        }

        try
        {
            data = JsonUtility.FromJson<SaveData>(File.ReadAllText(GetPath(slot)));
        }
        catch (Exception exception)
        {
            // A fájl a játékos gépén van: megsérülhet, átírhatja valaki. Ettől a játék nem állhat meg.
            Debug.LogWarning($"A(z) {slot}. mentés nem olvasható: {exception.Message}");
            return false;
        }

        // Üres fájlból null lesz; újabb játék mentését a régi nem érti.
        return data != null && data.Version >= 1 && data.Version <= CurrentVersion;
    }

    public static void Delete(int slot)
    {
        File.Delete(GetPath(slot));
    }

    private static string GetFolder()
    {
        return Path.Combine(Application.persistentDataPath, "saves");
    }

    private static string GetPath(int slot)
    {
        return Path.Combine(GetFolder(), $"slot{slot}.json");
    }
}
