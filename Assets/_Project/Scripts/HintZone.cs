using UnityEngine;

/// <summary>
/// Felirat a pálya egy pontján: addig látszik, amíg a hős a zónában áll. Olyan mozdulat megtanítására való,
/// amelyre a játékos magától nem jönne rá. A felirat egy gyerekobjektum a pályán, nem a HUD-on.
/// Triggernek beállított collider kell mellé.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class HintZone : MonoBehaviour
{
    [Tooltip("A felirat: ez jelenik meg, amikor a hős belép.")]
    [SerializeField] private GameObject _label;

    private void Awake()
    {
        _label.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerMovement _))
        {
            _label.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out PlayerMovement _))
        {
            _label.SetActive(false);
        }
    }
}
