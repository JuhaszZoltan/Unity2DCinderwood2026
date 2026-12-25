using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A táska panelje: annyi rekeszt épít, ahány rekeszes a hős táskája, mutatja a felemelt vagy a kijelölt tárgy nevét
/// és leírását, átrendezi a rekeszeket, és elhasználja a tárgyat. Azt, hogy mikor látszik, és hogy közben áll-e a játék,
/// nem ő dönti el: az a GameFlow dolga. A HUD InventoryPanel objektumára való.
/// </summary>
public class InventoryPanel : MonoBehaviour, IPlayerBindable
{
    // Ez a szám jelenti, hogy egyik rekesz sincs felemelve (érvényes sorszám nem lehet negatív).
    private const int NoSlot = -1;

    [Header("Rekeszek")]
    [Tooltip("Ez alá kerülnek a rekeszek (Grid Layout Group van rajta).")]
    [SerializeField] private Transform _slotParent;

    [Tooltip("Ebből a prefabból készül minden rekesz.")]
    [SerializeField] private InventorySlotButton _slotPrefab;

    [Header("Részletek")]
    [Tooltip("A kijelölt tárgy neve.")]
    [SerializeField] private TMP_Text _nameLabel;

    [Tooltip("A kijelölt tárgy leírása.")]
    [SerializeField] private TMP_Text _descriptionLabel;

    [Tooltip("A Use gomb; csak elhasználható tárgynál nyomható meg.")]
    [SerializeField] private Button _useButton;

    [Header("Hangok")]
    [Tooltip("A felület hangjait megszólaltató AudioSource (a HUD vásznon van).")]
    [SerializeField] private AudioSource _uiSource;

    [Tooltip("Rekesz felemelésekor és letételekor szól.")]
    [SerializeField] private AudioClip _moveSound;

    [Tooltip("Akkor szól, amikor a kijelölt tárgyat most nem lehet elhasználni.")]
    [SerializeField] private AudioClip _deniedSound;

    private Inventory _inventory;
    private PlayerItems _items;
    private InventorySlotButton[] _slots;
    private int _shownIndex;
    private int _liftedIndex = NoSlot;

    public void Bind(GameObject player)
    {
        _inventory = player.GetComponent<Inventory>();
        _items = player.GetComponent<PlayerItems>();
        _inventory.Changed += Inventory_Changed;
        CreateSlots(player);
    }

    private void OnDestroy()
    {
        if (_inventory != null)
        {
            _inventory.Changed -= Inventory_Changed;
        }
    }

    /// <summary>A GameFlow hívja, miután bekapcsolta a panelt: az első rekesz kapja a kijelölést.</summary>
    public void Open()
    {
        Lift(NoSlot);
        _slots[0].Select();
        ShowSlot(0);
    }

    /// <summary>A rekeszek hívják, amikor rájuk kerül a kijelölés: megmutatja a tárgy adatait.</summary>
    public void ShowSlot(int index)
    {
        _shownIndex = index;
        RefreshDetails();
    }

    /// <summary>
    /// A rekeszek hívják, amikor megnyomják őket. Az első megnyomás felemeli a rekesz tartalmát,
    /// a második (akár egy másik rekeszen) leteszi: a két rekesz tartalma helyet cserél.
    /// </summary>
    public void ClickSlot(int index)
    {
        if (_liftedIndex == NoSlot)
        {
            // Üres rekeszből nincs mit felemelni.
            if (_inventory.GetSlot(index) != null)
            {
                Lift(index);
                PlaySound(_moveSound);
            }

            return;
        }

        int from = _liftedIndex;
        Lift(NoSlot);
        PlaySound(_moveSound);
        _inventory.Swap(from, index);
    }

    /// <summary>A Use gomb hívja: elhasznál egy darabot a felemelt vagy a kijelölt rekeszből.</summary>
    public void Use()
    {
        _shownIndex = GetActiveIndex();
        Lift(NoSlot);

        if (!_items.TryUse(_shownIndex))
        {
            PlaySound(_deniedSound);
            return;
        }

        // Ha az utolsó darab fogyott el, a Use gomb kikapcsolt, és vele elveszett a kijelölés is:
        // visszaadjuk a rekesznek, különben a panelt billentyűzettel nem lehetne tovább kezelni.
        if (_inventory.GetSlot(_shownIndex) == null)
        {
            _slots[_shownIndex].Select();
        }
    }

    private void CreateSlots(GameObject player)
    {
        _slots = new InventorySlotButton[_inventory.Size];

        for (int i = 0; i < _slots.Length; i++)
        {
            string number = "";

            if (i < _items.QuickSlots)
            {
                number = (i + 1).ToString();
            }

            _slots[i] = Instantiate(_slotPrefab, _slotParent);
            _slots[i].Setup(this, i, number, player);
        }
    }

    // Megjegyzi, melyik rekesz van felemelve, és csak azon mutatja a jelet.
    private void Lift(int index)
    {
        _liftedIndex = index;

        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].ShowLifted(i == _liftedIndex);
        }
    }

    // Amíg egy rekesz fel van emelve, a részletek és a Use gomb arra vonatkoznak, nem a kijelöltre.
    // Így billentyűzettel is el lehet jutni a tárgytól a Use gombig: útközben a kijelölés más rekeszeken is áthalad.
    private int GetActiveIndex()
    {
        if (_liftedIndex != NoSlot)
        {
            return _liftedIndex;
        }

        return _shownIndex;
    }

    private void Inventory_Changed()
    {
        RefreshDetails();
    }

    private void RefreshDetails()
    {
        ItemStack stack = _inventory.GetSlot(GetActiveIndex());

        if (stack == null)
        {
            _nameLabel.text = "Empty";
            _descriptionLabel.text = "";
            _useButton.interactable = false;
            return;
        }

        _nameLabel.text = stack.Item.DisplayName;
        _descriptionLabel.text = stack.Item.Description;
        _useButton.interactable = stack.Item.Type == ItemType.Consumable;
    }

    private void PlaySound(AudioClip clip)
    {
        if (_uiSource == null || clip == null)
        {
            return;
        }

        _uiSource.PlayOneShot(clip);
    }
}
