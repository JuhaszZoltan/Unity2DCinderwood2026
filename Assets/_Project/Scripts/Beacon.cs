using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// A torony jelzőtüze, a játék célja. Amíg a varázsló él, sötét, és nem lehet vele semmit kezdeni.
/// Utána az Interact gombra meggyullad, lassan bevilágítja a termet, majd betölti a győzelem jelenetét.
/// Trigger colliderrel rendelkező GameObjectre való.
/// </summary>
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(AudioSource))]
public class Beacon : MonoBehaviour, IInteractable
{
    [Tooltip("Ezek a gyerekobjektumok kapcsolódnak be, amikor meggyullad (láng, lámpa).")]
    [SerializeField] private GameObject[] _fire;

    [Tooltip("A terem általános fényei (Global Light 2D, az előtéré és a háttéré): a tűz ezeket is felerősíti.")]
    [SerializeField] private Light2D[] _roomLights;

    [Tooltip("Ilyen színű lesz mindegyik fény.")]
    [SerializeField] private Color _warmColor = new Color(1f, 0.9f, 0.7f);

    [Tooltip("Ennyiszeresére erősödik mindegyik fény.")]
    [SerializeField] private float _brightenFactor = 2.7f;

    [Tooltip("Ennyi másodperc alatt világosodik ki a terem.")]
    [SerializeField] private float _brightenTime = 2f;

    [Tooltip("A teljes fényben ennyi másodpercig marad még a pálya.")]
    [SerializeField] private float _holdTime = 1.5f;

    [Tooltip("A következő jelenet neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _nextScene = "Victory";

    private AudioSource _source;
    private bool _isReady;
    private bool _isLit;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    /// <summary>A varázsló halálakor a BossFight hívja: innentől meg lehet gyújtani.</summary>
    public void MakeReady()
    {
        _isReady = true;
    }

    public string GetPrompt(GameObject actor)
    {
        if (!_isReady || _isLit)
        {
            return "";
        }

        return "Light the beacon";
    }

    public void Interact(GameObject actor)
    {
        if (!_isReady || _isLit || !actor.TryGetComponent(out PlayerSession session))
        {
            return;
        }

        _isLit = true;
        _source.Play();

        foreach (GameObject part in _fire)
        {
            part.SetActive(true);
        }

        StartCoroutine(Finish(session));
    }

    private IEnumerator Finish(PlayerSession session)
    {
        // Egyszerre indulnak, mindegyik a saját fényét viszi. Nincs előttük yield return, tehát nem várunk rájuk.
        foreach (Light2D roomLight in _roomLights)
        {
            StartCoroutine(Brighten(roomLight));
        }

        yield return new WaitForSeconds(_brightenTime + _holdTime);

        session.Save();
        LevelProgress.Clear();
        SceneManager.LoadScene(_nextScene);
    }

    // Képkockánként egy kicsit: a ciklus minden köre után átadjuk a vezérlést, és a következő képkockában folytatjuk.
    private IEnumerator Brighten(Light2D roomLight)
    {
        Color startColor = roomLight.color;
        float startIntensity = roomLight.intensity;
        float endIntensity = startIntensity * _brightenFactor;
        float elapsed = 0f;

        while (elapsed < _brightenTime)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / _brightenTime);

            roomLight.color = Color.Lerp(startColor, _warmColor, progress);
            roomLight.intensity = Mathf.Lerp(startIntensity, endIntensity, progress);

            yield return null;
        }
    }
}
