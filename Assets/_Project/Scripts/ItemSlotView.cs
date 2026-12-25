using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Egy rekesz képe a gyorssávon és a táskapanelen: a táska megadott sorszámú rekeszének tárgyát és darabszámát mutatja.
/// Az Inventory Changed eseményére rajzolja újra magát.
/// </summary>
public class ItemSlotView : MonoBehaviour, IPlayerBindable
{
    [Tooltip("Melyik rekeszt mutatja. A sorszám 0-tól indul: az 1-es gombhoz a 0 tartozik.")]
    [SerializeField] private int _slotIndex;

    [Tooltip("A tárgy képét mutató Image.")]
    [SerializeField] private Image _icon;

    [Tooltip("A darabszámot mutató szöveg.")]
    [SerializeField] private TMP_Text _countLabel;

    private Inventory _inventory;

    /// <summary>Megmondja, melyik rekeszt mutassa. A táskapanel hívja, amely a rekeszeit futás közben hozza létre.</summary>
    public void SetSlot(int slotIndex)
    {
        _slotIndex = slotIndex;
    }

    public void Bind(GameObject player)
    {
        _inventory = player.GetComponent<Inventory>();
        _inventory.Changed += Inventory_Changed;
        Refresh();
    }

    private void OnDestroy()
    {
        if (_inventory != null)
        {
            _inventory.Changed -= Inventory_Changed;
        }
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
