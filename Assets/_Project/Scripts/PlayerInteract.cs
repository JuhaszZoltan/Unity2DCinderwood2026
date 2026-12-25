using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Figyeli, van-e a hős közelében olyan dolog, amellyel lehet valamit kezdeni (IInteractable), és az Interact gombra szól neki.
/// Hogy mi történik, azt a megszólított dönti el. A gombjelzés (InteractPrompt) is innen tudja meg, mi van a hős előtt.
/// A hős GameObjectjére való.
/// </summary>
public class PlayerInteract : MonoBehaviour
{
    [Tooltip("A keresés középpontja a hős pozíciójához (a talpához) képest.")]
    [SerializeField] private Vector2 _centerOffset = new Vector2(0f, 1f);

    [Tooltip("A keresés sugara unitban: ilyen közel kell állni a kapuhoz.")]
    [SerializeField] private float _radius = 1.2f;

    [Tooltip("Ezeken a layereken keres (Default).")]
    [SerializeField] private LayerMask _layers;

    private readonly List<Collider2D> _hits = new List<Collider2D>();
    private ContactFilter2D _filter;
    private InputAction _interactAction;
    private IInteractable _target;

    /// <summary>Amivel a hős most kezdhet valamit, vagy null, ha nincs ilyen a közelében.</summary>
    public IInteractable Target => _target;

    private void Awake()
    {
        _interactAction = InputSystem.actions.FindAction("Interact");

        // Itt a trigger is számít: a megszólítható dolognak nem kell szilárdnak lennie.
        _filter.SetLayerMask(_layers);
        _filter.useTriggers = true;
    }

    // A halott hős nem kezdhet semmivel semmit: a PlayerDeath kikapcsolja ezt a scriptet.
    private void OnDisable()
    {
        _target = null;
    }

    private void Update()
    {
        _target = FindTarget();

        if (_target != null && _interactAction.WasPressedThisFrame())
        {
            _target.Interact(gameObject);
        }
    }

    // Az első megszólítható dolog a körben: egy gombnyomás egy dolgot szólít meg.
    private IInteractable FindTarget()
    {
        Physics2D.OverlapCircle(GetCenter(), _radius, _filter, _hits);

        foreach (Collider2D hit in _hits)
        {
            if (hit.TryGetComponent(out IInteractable target))
            {
                return target;
            }
        }

        return null;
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
