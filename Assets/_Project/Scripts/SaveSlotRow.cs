using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Egy mentés sora a főmenüben: megmutatja, hol tart a játék, megnyomva folytatja vagy elindítja, és törölni is lehet.
/// A SavesPanel soraira való.
/// </summary>
public class SaveSlotRow : MonoBehaviour
{
    [Tooltip("A mentés száma: 1, 2 vagy 3.")]
    [SerializeField] private int _slot = 1;

    [Tooltip("A panel, amely elindítja a játékot.")]
    [SerializeField] private SavesPanel _panel;

    [Tooltip("A sor gombja; ezzel indul vagy folytatódik a játék.")]
    [SerializeField] private Button _button;

    [Tooltip("A sor gombjának felirata.")]
    [SerializeField] private TMP_Text _label;

    [Tooltip("A törlés gombja; üres mentésnél nem nyomható meg.")]
    [SerializeField] private Button _deleteButton;

    [Tooltip("A törlés gombjának felirata.")]
    [SerializeField] private TMP_Text _deleteLabel;

    private bool _isConfirming;

    /// <summary>Újraolvassa a mentést, és kiírja, mi van benne.</summary>
    public void Refresh()
    {
        _isConfirming = false;
        _deleteLabel.text = "Delete";

        bool exists = SaveStore.Exists(_slot);
        _deleteButton.interactable = exists;
        _button.interactable = true;

        if (!exists)
        {
            _label.text = $"{_slot}.  New game";
            return;
        }

        if (!SaveStore.TryLoad(_slot, out SaveData data))
        {
            // Sérült fájl: elindítani nem lehet, törölni igen.
            _label.text = $"{_slot}.  Unreadable save";
            _button.interactable = false;
            return;
        }

        _label.text = $"{_slot}.  {data.LevelName}   {GameSession.FormatTime(data.PlayTime)}   {data.Coins} coins";
    }

    /// <summary>A kijelölést erre a sorra teszi. Ha a mentés nem olvasható, a törlés gombjára.</summary>
    public void Select()
    {
        if (_button.interactable)
        {
            _button.Select();
        }
        else
        {
            _deleteButton.Select();
        }
    }

    /// <summary>A sor gombja hívja.</summary>
    public void Choose()
    {
        _panel.StartGame(_slot);
    }

    /// <summary>A törlés gombja hívja. A törlés nem vonható vissza, ezért két megnyomás kell hozzá.</summary>
    public void Delete()
    {
        if (!_isConfirming)
        {
            _isConfirming = true;
            _deleteLabel.text = "Sure?";
            return;
        }

        SaveStore.Delete(_slot);
        Refresh();
        Select();
    }
}
