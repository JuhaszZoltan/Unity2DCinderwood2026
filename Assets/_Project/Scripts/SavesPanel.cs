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

    [Tooltip("A választható hősök listája: ebből keressük vissza a mentett hőst.")]
    [SerializeField] private HeroCatalog _heroCatalog;

    [Tooltip("A nehézségi szintek listája: ebből keressük vissza a mentett szintet.")]
    [SerializeField] private DifficultyCatalog _difficultyCatalog;

    [Tooltip("A hősválasztó panel: üres mentési helynél ez következik.")]
    [SerializeField] private HeroPanel _heroPanel;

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

    /// <summary>A sorok hívják: folytatja a mentett játékot, üres helynél a hősválasztót nyitja meg.</summary>
    public void StartGame(int slot)
    {
        if (SaveStore.TryLoad(slot, out SaveData data))
        {
            GameSession.Load(slot, data, _catalog, _heroCatalog, _difficultyCatalog);
            SceneManager.LoadScene(data.Scene);
            return;
        }

        gameObject.SetActive(false);
        _heroPanel.gameObject.SetActive(true);
        _heroPanel.Open(slot);
    }

    /// <summary>A hősválasztó hívja: új játék ezen a mentési helyen, ezzel a hőssel és nehézséggel.</summary>
    public void StartNewGame(int slot, HeroData hero, DifficultyData difficulty)
    {
        GameSession.StartNew(slot, hero, difficulty);
        SceneManager.LoadScene(_firstLevel);
    }
}
