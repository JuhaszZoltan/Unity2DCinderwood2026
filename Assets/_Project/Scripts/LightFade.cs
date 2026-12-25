using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Felvillanás: a lámpa teljes erővel gyullad ki, és a megadott idő alatt kialszik.
/// Rövid életű effektprefabok (robbanás, lobbanás) lámpájára való; az objektumot nem ő tünteti el.
/// </summary>
[RequireComponent(typeof(Light2D))]
public class LightFade : MonoBehaviour
{
    [Tooltip("Ennyi másodperc alatt alszik ki.")]
    [SerializeField] private float _duration = 0.3f;

    private Light2D _light;
    private float _startIntensity;
    private float _age;

    private void Awake()
    {
        _light = GetComponent<Light2D>();
        _startIntensity = _light.intensity;
    }

    private void Update()
    {
        _age += Time.deltaTime;

        // 1-ről indul, és 0-ig fogy; a Clamp01 miatt a végén nem lesz negatív.
        float remaining = Mathf.Clamp01(1f - _age / _duration);
        _light.intensity = _startIntensity * remaining;
    }
}
