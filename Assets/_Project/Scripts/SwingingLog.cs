using UnityEngine;

/// <summary>
/// Életben tartja a lengő rönk mozgását: a csukló motorja mindig arra tol, amerre a rönk éppen leng, ahogy a hintát lökik.
/// A kilengés határát a Hinge Joint 2D Angle Limits beállítása adja, a tolás erejét a motor legnagyobb nyomatéka.
/// </summary>
[RequireComponent(typeof(HingeJoint2D))]
public class SwingingLog : MonoBehaviour
{
    [Tooltip("A motor célsebessége fok/másodpercben. Nagyobb legyen, mint amilyen gyorsan a rönk magától leng.")]
    [SerializeField] private float _motorSpeed = 300f;

    [Tooltip("Ha be van pipálva, az első lökés a másik irányba megy: két egymás melletti rönk így nem egyszerre leng.")]
    [SerializeField] private bool _startsReversed;

    private HingeJoint2D _joint;
    private float _direction = 1f;

    private void Awake()
    {
        _joint = GetComponent<HingeJoint2D>();

        if (_startsReversed)
        {
            _direction = -1f;
        }
    }

    private void FixedUpdate()
    {
        // A holtponton a sebesség egy pillanatra nulla: ott az előző irány marad érvényben.
        if (_joint.jointSpeed > 1f)
        {
            _direction = 1f;
        }
        else if (_joint.jointSpeed < -1f)
        {
            _direction = -1f;
        }

        // A motor struct: a másolatát módosítjuk, és az egészet visszaadjuk a jointnak.
        JointMotor2D motor = _joint.motor;
        motor.motorSpeed = _direction * _motorSpeed;
        _joint.motor = motor;
    }
}
