using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Felvételi üzenet: ha a hős táskájába új tárgy kerül, néhány másodpercre megmutatja a képét, a nevét és a leírását.
/// Minden szövege a tárgy adatlapjáról (ItemData) jön. A HUD PickupNotice objektumára való.
/// </summary>
public class PickupNotice : MonoBehaviour, IPlayerBindable
{
    [Tooltip("Az üzenet háttere: ez jelenik meg és tűnik el.")]
    [SerializeField] private GameObject _panel;

    [Tooltip("A tárgy képe.")]
    [SerializeField] private Image _icon;

    [Tooltip("A tárgy neve.")]
    [SerializeField] private TMP_Text _nameLabel;

    [Tooltip("A tárgy leírása.")]
    [SerializeField] private TMP_Text _descriptionLabel;

    [Tooltip("Ennyi másodpercig látszik.")]
    [SerializeField] private float _showTime = 4f;

    private Inventory _inventory;
    private float _timer;

    private void Awake()
    {
        _panel.SetActive(false);
    }

    public void Bind(GameObject player)
    {
        _inventory = player.GetComponent<Inventory>();
        _inventory.ItemAdded += Inventory_ItemAdded;
    }

    private void OnDestroy()
    {
        if (_inventory != null)
        {
            _inventory.ItemAdded -= Inventory_ItemAdded;
        }
    }

    private void Update()
    {
        if (_timer <= 0f)
        {
            return;
        }

        // Szünetben a Time.deltaTime nulla: aki közben megállítja a játékot, az sem marad le az üzenetről.
        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            _panel.SetActive(false);
        }
    }

    private void Inventory_ItemAdded(ItemData item)
    {
        _icon.sprite = item.Icon;
        _nameLabel.text = item.DisplayName;
        _descriptionLabel.text = item.Description;

        // Ha az előző üzenet még látszik, az új átveszi a helyét, és újraindul az idő.
        _timer = _showTime;
        _panel.SetActive(true);
    }
}
