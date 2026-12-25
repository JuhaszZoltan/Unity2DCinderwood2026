using UnityEngine;

/// <summary>
/// A küzdőtér kapuja: induláskor fölhúzva várja a hőst, és a csata kezdetén lezuhan mögötte.
/// A szerkesztőben a csukott állapotában kell a helyére tenni; a fölhúzott helyét a script számolja ki.
/// Kinematikus testű GameObjectre való.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class ArenaGate : MonoBehaviour
{
    [Tooltip("Nyitva ennyivel áll a csukott helye fölött.")]
    [SerializeField] private Vector2 _openOffset = new Vector2(0f, 5f);

    [Tooltip("A záródás sebessége unit/másodpercben.")]
    [SerializeField] private float _closeSpeed = 14f;

    private Rigidbody2D _body;
    private AudioSource _source;
    private Vector2 _closedPosition;
    private bool _isClosing;

    private void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _source = GetComponent<AudioSource>();

        _closedPosition = transform.position;
        transform.position = _closedPosition + _openOffset;
    }

    /// <summary>Lezuhan, és zárva is marad. A csata kezdetén a BossFight hívja.</summary>
    public void Close()
    {
        _isClosing = true;
    }

    private void FixedUpdate()
    {
        if (!_isClosing)
        {
            return;
        }

        Vector2 next = Vector2.MoveTowards(_body.position, _closedPosition, _closeSpeed * Time.fixedDeltaTime);
        _body.MovePosition(next);

        if (next == _closedPosition)
        {
            _isClosing = false;
            _source.Play();
        }
    }
}
