using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Saját szerkesztőablak: egy Tilemapen minden csempét kicserél, amelyik egy megadott Tile assetből való.
/// A Tools > Swap Tiles menüpont nyitja meg. A csere visszavonható (Ctrl+Z).
/// Az Editor mappában van, ezért csak a szerkesztőben létezik, a kész játékba nem kerül bele.
/// </summary>
public class TileSwapWizard : ScriptableWizard
{
    [Tooltip("Ezen a Tilemapen cserélünk.")]
    [SerializeField] private Tilemap _tilemap;

    [Tooltip("Ezt a csempét keressük.")]
    [SerializeField] private TileBase _oldTile;

    [Tooltip("Ez kerül a helyére.")]
    [SerializeField] private TileBase _newTile;

    [MenuItem("Tools/Swap Tiles")]
    private static void Open()
    {
        TileSwapWizard wizard = DisplayWizard<TileSwapWizard>("Swap Tiles", "Swap");

        // Ha egy Tilemap van kijelölve, azzal kezdünk: egy mezővel kevesebbet kell kitölteni.
        if (Selection.activeGameObject != null)
        {
            wizard._tilemap = Selection.activeGameObject.GetComponent<Tilemap>();
        }
    }

    // A Unity hívja, valahányszor az ablak valamelyik mezője megváltozik.
    private void OnWizardUpdate()
    {
        helpString = "Minden Old Tile csempét New Tile csempére cserél a Tilemapen.";
        isValid = _tilemap != null && _oldTile != null && _newTile != null;
    }

    // A Swap gomb hívja.
    private void OnWizardCreate()
    {
        // Előbb elmentjük a mostani állapotot a visszavonáshoz, csak utána nyúlunk hozzá.
        Undo.RegisterCompleteObjectUndo(_tilemap, "Swap Tiles");
        _tilemap.SwapTile(_oldTile, _newTile);
        Debug.Log($"Csere kész: {_oldTile.name} → {_newTile.name}", _tilemap);
    }
}
