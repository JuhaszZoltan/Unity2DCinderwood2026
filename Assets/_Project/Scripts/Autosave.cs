using UnityEngine;

/// <summary>
/// Automatikus mentés: kiírja, hogy a játékos idáig eljutott, és mi van nála. A jelenet elején magától ment,
/// később az ellenőrzőpont kéri meg rá.
/// Minden pályán egy GameObjectre való (Level), és a győzelem jelenetébe is kell egy.
/// </summary>
public class Autosave : MonoBehaviour
{
    [Tooltip("A pálya neve a mentések listájában.")]
    [SerializeField] private string _levelName;

    private void Start()
    {
        Save();
    }

    /// <summary>Kiírja a mostani állapotot a kiválasztott mentésbe. Az ellenőrzőpont is ezt hívja.</summary>
    public void Save()
    {
        // Ha a szerkesztőben egyenesen egy pályát indítunk, nincs kiválasztott mentés: ilyenkor nem írunk semmit.
        if (GameSession.SaveSlot == GameSession.NoSlot)
        {
            return;
        }

        SaveStore.Save(GameSession.SaveSlot, GameSession.ToSaveData(gameObject.scene.name, _levelName));
    }
}
