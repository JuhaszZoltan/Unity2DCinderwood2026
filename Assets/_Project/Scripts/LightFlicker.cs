using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Tűz fénye: a lámpa erőssége és sugara folyamatosan, simán hullámzik az eredeti érték körül.
/// Bármelyik Spot Light 2D mellé tehető (parázstartó, a hős botja, lövedék).
/// </summary>
[RequireComponent(typeof(Light2D))]
public class LightFlicker : MonoBehaviour
{
    [Tooltip("A hullámzás mértéke az eredeti értékhez képest (0.2 = legfeljebb 20% fel vagy le).")]
    [Range(0f, 1f)]
    [SerializeField] private float _amount = 0.2f;

    [Tooltip("A hullámzás gyorsasága. A tűz kb. 3-5, a nyugodt parázs 1.")]
    [SerializeField] private float _speed = 4f;

    private Light2D _light;
    private float _baseIntensity;
    private float _baseRadius;

    // Mindegyik lámpa máshol olvassa a zajt, különben az összes egyszerre lobbanna.
    private float _offset;

    private void Awake()
    {
        _light = GetComponent<Light2D>();
        _baseIntensity = _light.intensity;
        _baseRadius = _light.pointLightOuterRadius;
        _offset = Random.Range(0f, 100f);
    }

    private void Update()
    {
        // A PerlinNoise kb. 0 és 1 közötti, simán változó számot ad: ebből lesz a -1 és 1 közötti hullám.
        float wave = Mathf.PerlinNoise(_offset, Time.time * _speed) * 2f - 1f;

        _light.intensity = _baseIntensity * (1f + wave * _amount);
        _light.pointLightOuterRadius = _baseRadius * (1f + wave * _amount * 0.5f);
    }
}
