using UnityEngine;

/// <summary>
/// Egy háttérréteget részben a kamerával együtt mozgat: ettől a réteg távolabbinak látszik (parallaxis).
/// Olyan GameObjectre való, amelynek Sprite Renderere Tiled módban legalább három képnyi széles.
/// A kamerát nem keresi meg: az Inspectorban kell behúzni.
/// Függőlegesen a réteg teljesen a kamerával megy: a háttérképek pontosan egy képernyőnyi magasak,
/// így a kamera fölött és alatt soha nem marad üres sáv.
/// </summary>
// A háttérnek a kamera UTÁN kell igazodnia. A kamerát a 9. fejezettől a Cinemachine mozgatja,
// szintén a LateUpdate-ben; ez a sor mondja meg, hogy a mi LateUpdate-ünk később fusson az övénél.
[DefaultExecutionOrder(100)]
public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("A kamera, amelyet a réteg követ (MainCamera).")]
    [SerializeField] private Transform _cameraTransform;

    [Tooltip("Mennyire követi a kamerát. 0: a világgal együtt marad; 1: a képernyőn áll. Minél nagyobb, annál távolabbinak látszik a réteg.")]
    [SerializeField, Range(0f, 1f)] private float _followFactor = 0.5f;

    [Tooltip("Egy ismétlődő kép szélessége unitban (512 képpont / 32 PPU = 16).")]
    [SerializeField] private float _tileWidth = 16f;

    private Vector3 _startPosition;

    private void Awake()
    {
        _startPosition = transform.position;
    }

    // LateUpdate, nem Update: ekkor a kamera ebben a képkockában már a végleges helyén van.
    private void LateUpdate()
    {
        Vector3 cameraPosition = _cameraTransform.position;
        float followed = cameraPosition.x * _followFactor;
        float lag = cameraPosition.x - followed;

        // Ha a lemaradás eléri egy kép szélességét, a réteg egy képnyit előreugrik.
        // A minta ismétlődik, ezért az ugrás a Game nézetben nem látszik.
        float wrap = Mathf.Round(lag / _tileWidth) * _tileWidth;

        transform.position = new Vector3(
            _startPosition.x + followed + wrap,
            _startPosition.y + cameraPosition.y,
            _startPosition.z);
    }
}
