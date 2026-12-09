using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A pálya alatti "takarító" trigger: ha a hős beleesik, rövid szünet után újraindítja a pályát.
/// Olyan GameObjectre való, amelyen trigger collider van.
/// </summary>
public class KillZone : MonoBehaviour
{
    [Tooltip("Ennyi másodperc telik el a lezuhanás és a pálya újraindulása között.")]
    [SerializeField] private float _restartDelay = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Csak a hős számít: egy tűzgolyó vagy egy leeső láda miatt nem indul újra a pálya.
        if (!other.CompareTag("Player"))
        {
            return;
        }

        Invoke(nameof(RestartLevel), _restartDelay);
    }

    private void RestartLevel()
    {
        // Az éppen futó jelenetet töltjük be újra: minden objektuma a mentett állapotából indul.
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }
}
