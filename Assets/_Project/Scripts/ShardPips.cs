using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Szilánkjelző: annyi pötty világít, ahány rúnaszilánk a hős táskájában van.
/// Ugyanaz a minta, mint az EmberPips, csak a szám máshonnan jön: a táskától (Inventory) kérdezi meg.
/// A HUD ShardPips objektumára való.
/// </summary>
public class ShardPips : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A szilánk adatlapja (ItemData asset).")]
    [SerializeField] private ItemData _shard;

    [Tooltip("A pöttyök képei balról jobbra; annyi legyen, ahány szilánk a kijárathoz kell.")]
    [SerializeField] private Image[] _pips;

    [Tooltip("A megszerzett szilánk színe. Fehérrel a kép a saját színeiben látszik.")]
    [SerializeField] private Color _fullColor = Color.white;

    [Tooltip("A hiányzó szilánk színe: a kép sötét árnyéka marad a helyén.")]
    [SerializeField] private Color _emptyColor = new Color(0.4f, 0.4f, 0.45f, 0.9f);

    private Inventory _inventory;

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
        int count = _inventory.CountOf(_shard);

        for (int i = 0; i < _pips.Length; i++)
        {
            if (i < count)
            {
                _pips[i].color = _fullColor;
            }
            else
            {
                _pips[i].color = _emptyColor;
            }
        }
    }
}
