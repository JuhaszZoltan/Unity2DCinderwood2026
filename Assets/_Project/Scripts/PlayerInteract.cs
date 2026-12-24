using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Az Interact gombra megkeresi a hős körül az első olyan dolgot, amellyel lehet valamit kezdeni (IInteractable),
/// és szól neki. Hogy mi történik, azt a megszólított dönti el. A hős GameObjectjére való.
/// </summary>
public class PlayerInteract : MonoBehaviour
{
    [Tooltip("A keresés középpontja a hős pozíciójához (a talpához) képest.")]
    [SerializeField] private Vector2 _centerOffset = new Vector2(0f, 1f);

    [Tooltip("A keresés sugara unitban: ilyen közel kell állni a kapuhoz.")]
    [SerializeField] private float _radius = 1.2f;

    [Tooltip("Ezeken a layereken keres (Default).")]
    [SerializeField] private LayerMask _layers;

    private InputAction _interactAction;

    private void Awake()
    {
        _interactAction = InputSystem.actions.FindAction("Interact");
    }

    private void Update()
    {
        if (_interactAction.WasPressedThisFrame())
        {
            Interact();
        }
    }

    private void Interact()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(GetCenter(), _radius, _layers);

        foreach (Collider2D hit in hits)
        {
            if (hit.TryGetComponent(out IInteractable target))
            {
                target.Interact(gameObject);

                // Egy gombnyomás egy dolgot szólít meg.
                return;
            }
        }
    }

    private Vector2 GetCenter()
    {
        Vector2 center = transform.position;
        return center + _centerOffset;
    }

    // A keresés körét rajzolja ki a Scene nézetben, amikor a hős ki van jelölve.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(GetCenter(), _radius);
    }
}
