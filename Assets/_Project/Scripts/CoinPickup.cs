using UnityEngine;

/// <summary>
/// Felvehető érme: ha olyan GameObject ér hozzá, amelyiknek erszénye (Wallet) van, az erszény gyarapszik,
/// és ez a GameObject megszűnik. Testvére az ItemPickup; a különbség, hogy az érme nem a táskába kerül.
/// </summary>
[RequireComponent(typeof(CircleCollider2D))]
public class CoinPickup : MonoBehaviour
{
    [Tooltip("Ennyi érmét ér.")]
    [SerializeField] private int _value = 1;

    [Tooltip("Felvételkor szól.")]
    [SerializeField] private AudioClip _pickupSound;

    [Tooltip("A hangot megszólaltató prefab (OneShotSound).")]
    [SerializeField] private OneShotSound _soundPrefab;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Wallet wallet))
        {
            return;
        }

        wallet.Add(_value);

        if (_pickupSound != null)
        {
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
