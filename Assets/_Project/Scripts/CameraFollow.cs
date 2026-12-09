using UnityEngine;

/// <summary>
/// Egyszerű követő kamera: a kamerát simán a célpont (a hős) után viszi.
/// A MainCamera objektumra való. A 9. fejezet első felében ezzel követjük a hőst;
/// a fejezet második felében a Cinemachine veszi át a helyét.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Tooltip("Akit a kamera követ (a Player objektum).")]
    [SerializeField] private Transform _target;

    [Tooltip("Mennyivel legyen a kamera közepe a célpont pivotjához képest eltolva. A hős pivotja a talpánál van, ezért a kamera feljebb néz.")]
    [SerializeField] private Vector2 _offset = new Vector2(0f, 2.5f);

    [Tooltip("Körülbelül ennyi másodperc alatt éri utol a kamera a célpontot. 0: mereven követi.")]
    [SerializeField] private float _smoothTime = 0.2f;

    // A SmoothDamp ebben tartja nyilván a kamera pillanatnyi sebességét két hívás között.
    private Vector3 _velocity;

    // LateUpdate, nem Update: ekkorra a hős ebben a képkockában már a végleges helyén van.
    private void LateUpdate()
    {
        // A cél a hős helye az eltolással. A Z a kameráé marad (-10): ha a hős Z értékét
        // vennénk át (0), a kamera a sprite-ok síkjába kerülne, és semmit sem látna.
        Vector3 goal = new Vector3(
            _target.position.x + _offset.x,
            _target.position.y + _offset.y,
            transform.position.z);

        // A SmoothDamp a jelenlegi helyről a cél felé visz, lágy indulással és megérkezéssel.
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref _velocity, _smoothTime);
    }
}
