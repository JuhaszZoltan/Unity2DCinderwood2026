using UnityEngine;

/// <summary>
/// Felvehető tárgy a pályán: ha olyan GameObject ér hozzá, amelyiknek táskája (Inventory) van, a tárgy a táskába kerül,
/// és ez a GameObject megszűnik. Ha a táska tele van, a tárgy a helyén marad.
/// A képét nem kell kézzel beállítani: az Item mezőbe húzott adatlap képét veszi át.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
public class ItemPickup : MonoBehaviour
{
    [Tooltip("A tárgy adatlapja (ItemData asset), amelyet a felvevő kap.")]
    [SerializeField] private ItemData _item;

    [Tooltip("Felvételkor szól.")]
    [SerializeField] private AudioClip _pickupSound;

    [Tooltip("A hangot megszólaltató prefab (OneShotSound).")]
    [SerializeField] private OneShotSound _soundPrefab;

    // A szerkesztő hívja meg, valahányszor az Inspectorban megváltozik ennek a componentnek egy mezője:
    // így a tárgy képe már szerkesztés közben is az adatlap képe.
    private void OnValidate()
    {
        if (_item != null)
        {
            GetComponent<SpriteRenderer>().sprite = _item.Icon;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Inventory inventory))
        {
            return;
        }

        if (!inventory.TryAdd(_item))
        {
            return;
        }

        if (_pickupSound != null)
        {
            // A hangot külön GameObject szólaltatja meg, mert ez itt a következő sorban megszűnik (16. fejezet).
            OneShotSound sound = Instantiate(_soundPrefab, transform.position, Quaternion.identity);
            sound.Play(_pickupSound);
        }

        if (TryGetComponent(out LevelObject levelObject))
        {
            levelObject.MarkDone();
        }

        Destroy(gameObject);
    }
}
