using UnityEngine;

/// <summary>
/// Egyetlen hangot játszik le, utána megszünteti a saját GameObjectjét.
/// Arra való, hogy a hang akkor is végigszóljon, ha az, aki kiváltotta (például egy szétlőtt láda), közben megszűnik.
/// Prefabként használjuk: a prefab AudioSource komponensén állítható a hangerő és a kimenet (Output).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class OneShotSound : MonoBehaviour
{
    [Tooltip("A hangmagasság véletlen eltérése: 0.1 esetén a hang 0.9 és 1.1 közötti magasságon szól.")]
    [SerializeField] private float _pitchVariation = 0.1f;

    /// <summary>Lejátssza a hangot, és a végén megszünteti ezt a GameObjectet.</summary>
    public void Play(AudioClip clip)
    {
        AudioSource source = GetComponent<AudioSource>();

        // Kis véletlen eltérés a hangmagasságban, hogy az ismétlődő hang ne legyen gépies.
        source.pitch = Random.Range(1f - _pitchVariation, 1f + _pitchVariation);
        source.clip = clip;
        source.Play();

        // Magasabb hangon a lejátszás gyorsabb, mélyebben lassabb: a hossz a pitch értékével osztódik.
        Destroy(gameObject, clip.length / source.pitch);
    }
}
