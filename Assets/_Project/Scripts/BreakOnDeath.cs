using UnityEngine;

/// <summary>
/// Összetörés halálkor (például a ládán): amikor a GameObject életereje elfogy, a törött képére vált,
/// és kikapcsolja a fizikáját, így át lehet sétálni rajta. Ha a tárgy éppen nem a talajon áll
/// (például egy másik láda tetején), akkor a törött képe a levegőben lógna, ezért egyszerűen eltűnik.
/// A Health Died eseményére iratkozik fel. Ahol ez a script dolgozik, ott a Health
/// Destroy On Death jelölője nincs bepipálva, különben a GameObject a képcsere után megszűnne.
/// </summary>
[RequireComponent(typeof(Health))]
[RequireComponent(typeof(Rigidbody2D))]
public class BreakOnDeath : MonoBehaviour
{
    [Tooltip("Erre a képre vált a Sprite Renderer, amikor az életerő elfogy.")]
    [SerializeField] private Sprite _brokenSprite;

    [Tooltip("Ezen a layeren van a talaj (Ground). A törött kép csak akkor marad meg, ha a tárgy a talajhoz ér.")]
    [SerializeField] private LayerMask _groundLayer;

    private Health _health;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _body;

    private void Awake()
    {
        _health = GetComponent<Health>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _body = GetComponent<Rigidbody2D>();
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
        // Ami nem ér a talajhoz, annak nincs hová letennie a roncsait: nyom nélkül eltűnik.
        if (!_body.IsTouchingLayers(_groundLayer))
        {
            Destroy(gameObject);
            return;
        }

        _spriteRenderer.sprite = _brokenSprite;

        // A kikapcsolt szimulációjú test megáll, és a collidere sem ér többé semmihez:
        // a roncs már csak díszlet, át lehet sétálni rajta, és ami rajta állt, az leesik a talajra.
        // (Ha csak a collidert kapcsolnánk ki, a test átzuhanna a talajon.)
        _body.simulated = false;
    }
}
