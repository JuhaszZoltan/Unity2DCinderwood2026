using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// A táskapanel egy rekesze: gomb, amely a tárgy képét és darabszámát is mutatja (ItemSlotView).
/// Az InventoryPanel hozza létre a prefabból, és megmondja neki, hányadik rekesz az övé.
/// A gomb csak szól a panelnek (kijelölték, megnyomták); hogy ilyenkor mi történjen, azt a panel tudja.
/// </summary>
public class InventorySlotButton : MonoBehaviour, ISelectHandler
{
    [Tooltip("A rekesz Button componente (ugyanezen az objektumon).")]
    [SerializeField] private Button _button;

    [Tooltip("A tárgy képét és darabszámát mutató component (ugyanezen az objektumon).")]
    [SerializeField] private ItemSlotView _view;

    [Tooltip("A gyorssáv gombjának száma a rekesz sarkában; a többi rekeszen üres marad.")]
    [SerializeField] private TMP_Text _numberLabel;

    [Tooltip("Akkor látszik, amikor a játékos ezt a rekeszt emelte fel.")]
    [SerializeField] private GameObject _liftedMark;

    private InventoryPanel _panel;
    private int _index;

    /// <summary>A panel hívja, rögtön a létrehozás után.</summary>
    public void Setup(InventoryPanel panel, int index, string number, GameObject player)
    {
        _panel = panel;
        _index = index;
        _numberLabel.text = number;
        _liftedMark.SetActive(false);
        _view.SetSlot(index);
        _view.Bind(player);
    }

    /// <summary>A kijelölést erre a rekeszre teszi.</summary>
    public void Select()
    {
        _button.Select();
    }

    public void ShowLifted(bool isLifted)
    {
        _liftedMark.SetActive(isLifted);
    }

    /// <summary>A prefabban a gomb On Click eseménye hívja.</summary>
    public void Click()
    {
        _panel.ClickSlot(_index);
    }

    // Az EventSystem hívja, amikor a kijelölés erre a gombra kerül (nyíllal, kontrollerrel vagy kattintással).
    public void OnSelect(BaseEventData eventData)
    {
        _panel.ShowSlot(_index);
    }
}
