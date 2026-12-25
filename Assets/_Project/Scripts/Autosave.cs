using UnityEngine;

/// <summary>
/// Automatikus mentés: a jelenet elején kiírja, hogy a játékos idáig eljutott, és mi van nála.
/// Minden pályán egy GameObjectre való (Level), és a győzelem jelenetébe is kell egy.
/// </summary>
public class Autosave : MonoBehaviour
{
    [Tooltip("A pálya neve a mentések listájában.")]
    [SerializeField] private string _levelName;

    private void Start()
    {
        // Ha a szerkesztőben egyenesen egy pályát indítunk, nincs kiválasztott mentés: ilyenkor nem írunk semmit.
        if (GameSession.SaveSlot == GameSession.NoSlot)
        {
            return;
        }

        SaveStore.Save(GameSession.SaveSlot, GameSession.ToSaveData(gameObject.scene.name, _levelName));
    }
}
