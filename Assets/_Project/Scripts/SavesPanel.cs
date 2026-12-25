using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A mentések panelje a főmenüben: három sor, mindegyik egy mentés. Üres sorból új játék indul, a többi folytatódik.
/// A MainMenu jelenet SavesPanel objektumára való.
/// </summary>
public class SavesPanel : MonoBehaviour
{
    [Tooltip("Az első pálya jelenetének neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _firstLevel = "Level01";

    [Tooltip("A játék tárgyainak listája: ebből keressük vissza a mentett tárgyakat.")]
    [SerializeField] private ItemCatalog _catalog;

    [Tooltip("A panel sorai, fentről lefelé.")]
    [SerializeField] private SaveSlotRow[] _rows;

    /// <summary>A MainMenu hívja, miután bekapcsolta a panelt.</summary>
    public void Open()
    {
        foreach (SaveSlotRow row in _rows)
        {
            row.Refresh();
        }

        _rows[0].Select();
    }

    /// <summary>A sorok hívják: folytatja a mentett játékot, vagy újat kezd.</summary>
    public void StartGame(int slot)
    {
        if (SaveStore.TryLoad(slot, out SaveData data))
        {
            GameSession.Load(slot, data, _catalog);
            SceneManager.LoadScene(data.Scene);
            return;
        }

        GameSession.StartNew(slot);
        SceneManager.LoadScene(_firstLevel);
    }
}
