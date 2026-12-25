using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>
/// Mi történt már meg ezen a pályán: melyik érme van felvéve, melyik láda tört össze, hol az utolsó ellenőrzőpont.
/// Két listát vezet. Ami az utolsó ellenőrzőpont óta történt, az függőben van, és halálkor elveszik;
/// az ellenőrzőpont véglegesíti. Statikus osztály, mint a GameSession: a pálya újratöltését túléli, a következő pályára nem megy át.
/// </summary>
[AutoStaticsCleanup]
public static partial class LevelProgress
{
    // Véglegesített események: újrakezdéskor is megmaradnak, és a mentésbe is bekerülnek.
    private static HashSet<string> _done = new HashSet<string>();

    // Függő események: az utolsó ellenőrzőpont óta történtek.
    private static HashSet<string> _pending = new HashSet<string>();

    public static bool HasCheckpoint { get; private set; }

    /// <summary>Innen folytatja a hős, ha a HasCheckpoint igaz.</summary>
    public static Vector2 CheckpointPosition { get; private set; }

    /// <summary>
    /// Azonosítót készít egy objektumnak a nevéből és a kezdőhelyéből. Awake-ben kell hívni, amíg az objektum nem mozdult el.
    /// </summary>
    public static string GetId(Transform target)
    {
        int x = Mathf.RoundToInt(target.position.x * 100f);
        int y = Mathf.RoundToInt(target.position.y * 100f);
        return $"{target.name} {x} {y}";
    }

    /// <summary>Igaz, ha az esemény az utolsó ellenőrzőpont előtt már megtörtént.</summary>
    public static bool IsDone(string id)
    {
        return _done.Contains(id);
    }

    /// <summary>Feljegyzi, hogy az objektummal megtörtént, ami vele történhet. Egyelőre csak függőben.</summary>
    public static void MarkDone(string id)
    {
        _pending.Add(id);
    }

    /// <summary>Véglegesít: ami eddig történt, az megtörtént. Az ellenőrzőpont hívja.</summary>
    public static void Commit(Vector2 position)
    {
        _done.UnionWith(_pending);
        _pending.Clear();
        CheckpointPosition = position;
        HasCheckpoint = true;
    }

    /// <summary>Visszavon: elfelejti, ami az utolsó ellenőrzőpont óta történt. A pálya elején hívjuk.</summary>
    public static void Rollback()
    {
        _pending.Clear();
    }

    /// <summary>Új pálya vagy új játék: semmi nem történt még meg.</summary>
    public static void Clear()
    {
        _done.Clear();
        _pending.Clear();
        CheckpointPosition = Vector2.zero;
        HasCheckpoint = false;
    }

    /// <summary>Beírja a véglegesített állapotot a mentés dokumentumába.</summary>
    public static void WriteTo(SaveData data)
    {
        data.HasCheckpoint = HasCheckpoint;
        data.CheckpointPosition = CheckpointPosition;
        data.Done = new string[_done.Count];
        _done.CopyTo(data.Done);
    }

    /// <summary>Visszaolvassa a mentésből. Előtte Clear kell; ezt a GameSession intézi.</summary>
    public static void ReadFrom(SaveData data)
    {
        HasCheckpoint = data.HasCheckpoint;
        CheckpointPosition = data.CheckpointPosition;
        _done.UnionWith(data.Done);
    }
}
