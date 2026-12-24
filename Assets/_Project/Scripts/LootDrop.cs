using UnityEngine;

/// <summary>
/// Zsákmány: amikor a GameObject életereje elfogy, a megadott eséllyel a listából véletlenül választott prefabot
/// (felvehető tárgyat vagy érmét) hagy maga után. Ládára és ellenségre egyaránt való.
/// A Health Died eseményére iratkozik fel.
/// </summary>
[RequireComponent(typeof(Health))]
public class LootDrop : MonoBehaviour
{
    [Tooltip("Ekkora eséllyel hagy maga után valamit (0 = soha, 1 = mindig).")]
    [Range(0f, 1f)]
    [SerializeField] private float _chance = 0.5f;

    [Tooltip("Ezek közül választ véletlenül egyet. Ami többször szerepel a listában, az gyakrabban esik.")]
    [SerializeField] private GameObject[] _drops;

    [Tooltip("A zsákmány helye a GameObject pozíciójához képest.")]
    [SerializeField] private Vector2 _offset = new Vector2(0f, 0.5f);

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.Died += Health_Died;
    }

    private void OnDisable()
    {
        _health.Died -= Health_Died;
    }

    private void Health_Died()
    {
        if (_drops.Length == 0 || Random.value >= _chance)
        {
            return;
        }

        // Egész számoknál a Random.Range felső határa már nem esik bele: 0-tól Length - 1-ig ad számot.
        GameObject prefab = _drops[Random.Range(0, _drops.Length)];
        Vector2 position = (Vector2)transform.position + _offset;

        Instantiate(prefab, position, Quaternion.identity);
    }
}
