using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Egy rekesz képe a HUD-on: a táska megadott sorszámú rekeszének tárgyát és darabszámát mutatja.
/// Az Inventory Changed eseményére rajzolja újra magát.
/// </summary>
public class ItemSlotView : MonoBehaviour
{
    [Tooltip("A hős táskája.")]
    [SerializeField] private Inventory _inventory;

    [Tooltip("Melyik rekeszt mutatja. A sorszám 0-tól indul: az 1-es gombhoz a 0 tartozik.")]
    [SerializeField] private int _slotIndex;

    [Tooltip("A tárgy képét mutató Image.")]
    [SerializeField] private Image _icon;

    [Tooltip("A darabszámot mutató szöveg.")]
    [SerializeField] private TMP_Text _countLabel;

    private void OnEnable()
    {
        _inventory.Changed += Inventory_Changed;
    }

    private void OnDisable()
    {
        _inventory.Changed -= Inventory_Changed;
    }

    private void Start()
    {
        Refresh();
    }

    private void Inventory_Changed()
    {
        Refresh();
    }

    private void Refresh()
    {
        ItemStack stack = _inventory.GetSlot(_slotIndex);

        if (stack == null)
        {
            _icon.enabled = false;
            _countLabel.text = "";
            return;
        }

        _icon.enabled = true;
        _icon.sprite = stack.Item.Icon;

        // Egyetlen darabnál nem írunk számot: a kép maga jelenti az egyet.
        if (stack.Count > 1)
        {
            _countLabel.text = stack.Count.ToString();
        }
        else
        {
            _countLabel.text = "";
        }
    }
}
