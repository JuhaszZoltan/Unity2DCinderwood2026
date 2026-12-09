using UnityEngine;

/// <summary>
/// Egyenletes sebességgel forgatja a GameObjectet a Z tengely körül.
/// Bármilyen GameObjectre tehető; a Sandbox scene-ben a Coin használja.
/// Az életciklus-metódusai naplóznak, hogy a Console-ban látsszon a sorrendjük.
/// </summary>
public class Spinner : MonoBehaviour
{
    [Tooltip("Forgási sebesség fok/másodpercben. Negatív érték: az óramutató járásával egyező irány.")]
    [SerializeField] private float _degreesPerSecond = 90f;

    private void Awake()
    {
        Debug.Log($"{name}: Awake");
    }

    private void Start()
    {
        Debug.Log($"{name}: Start");
    }

    private void Update()
    {
        // A Time.deltaTime miatt a sebesség másodpercenként értendő, nem képkockánként.
        transform.Rotate(0f, 0f, _degreesPerSecond * Time.deltaTime);
    }

    private void OnDestroy()
    {
        Debug.Log($"{name}: OnDestroy");
    }
}
