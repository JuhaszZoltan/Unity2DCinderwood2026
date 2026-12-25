using UnityEngine;
using Screen = UnityEngine.Device.Screen;

/// <summary>
/// A Rect Transformot a képernyő biztonságos részére igazítja: oda, ahová nem lóg be a kameralyuk, a lekerekített sarok
/// vagy a rendszer sávja. A vászon közvetlen gyerekére való; ami a gyereke, az mind a biztonságos részen belül marad.
/// Számítógépen a teljes ablak biztonságos, ott nem változtat semmit.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private RectTransform _rectTransform;
    private Rect _appliedArea;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        // A telefon elforgatásakor a biztonságos rész is megváltozik.
        if (Screen.safeArea != _appliedArea)
        {
            Apply(Screen.safeArea);
        }
    }

    private void Apply(Rect area)
    {
        _appliedArea = area;

        // A safeArea képpontban van, a horgony a szülő arányában (0 és 1 között).
        Vector2 screenSize = new Vector2(Screen.width, Screen.height);
        _rectTransform.anchorMin = area.min / screenSize;
        _rectTransform.anchorMax = area.max / screenSize;
        _rectTransform.offsetMin = Vector2.zero;
        _rectTransform.offsetMax = Vector2.zero;
    }
}
