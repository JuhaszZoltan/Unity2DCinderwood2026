using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Ideiglenes segédscript: a Move akcióval (A/D, nyilak, gamepad) vízszintesen mozgatja a kamerát.
/// A MainCamera objektumon van, amíg nincs hős, akit a kamera követhetne; a 9. fejezetben lekerül róla.
/// A projektszintű Input System-akciókra (InputSystem_Actions) támaszkodik.
/// </summary>
public class DebugCameraPan : MonoBehaviour
{
    [Tooltip("A kamera sebessége unit/másodpercben.")]
    [SerializeField] private float _speed = 6f;

    private InputAction _moveAction;

    private void Awake()
    {
        // Az akciót egyszer keressük meg, nem minden képkockában.
        _moveAction = InputSystem.actions.FindAction("Move");
    }

    private void Update()
    {
        // A Move értéke Vector2; itt csak a vízszintes összetevő kell (balra -1, jobbra +1).
        Vector2 move = _moveAction.ReadValue<Vector2>();
        transform.Translate(move.x * _speed * Time.deltaTime, 0f, 0f);
    }
}
