using UnityEngine;

/// <summary>
/// A hősválasztó a főmenüben. Akkor nyílik meg, ha a játékos üres mentési helyet választott.
/// </summary>
public class HeroPanel : MonoBehaviour
{
    [Tooltip("A mentések panelje: ő indítja a játékot.")]
    [SerializeField] private SavesPanel _savesPanel;

    [Tooltip("A hősök kártyái, balról jobbra.")]
    [SerializeField] private HeroCard[] _cards;

    private int _slot;

    /// <summary>A SavesPanel hívja, miután bekapcsolta a panelt.</summary>
    public void Open(int slot)
    {
        _slot = slot;
        _cards[0].Select();
    }

    /// <summary>A kártyák hívják.</summary>
    public void Choose(HeroData hero)
    {
        _savesPanel.StartNewGame(_slot, hero);
    }
}
