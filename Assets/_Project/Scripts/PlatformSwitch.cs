using UnityEngine;
using Application = UnityEngine.Device.Application;

/// <summary>
/// Telefonon és számítógépen más-más objektumokat mutat. A képernyőgombok csak telefonon kellenek,
/// a képességsáv és a billentyűk átkötése csak számítógépen.
/// A HUD és az OptionsPanel prefab gyökerére való.
/// </summary>
public class PlatformSwitch : MonoBehaviour
{
    [Tooltip("Csak telefonon és táblagépen látszik.")]
    [SerializeField] private GameObject[] _mobileOnly;

    [Tooltip("Csak számítógépen látszik.")]
    [SerializeField] private GameObject[] _desktopOnly;

    private void Awake()
    {
        bool isMobile = Application.isMobilePlatform;

        foreach (GameObject item in _mobileOnly)
        {
            item.SetActive(isMobile);
        }

        foreach (GameObject item in _desktopOnly)
        {
            item.SetActive(!isMobile);
        }
    }
}
