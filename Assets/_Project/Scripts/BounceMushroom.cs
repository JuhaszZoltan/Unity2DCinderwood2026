using UnityEngine;

/// <summary>
/// Ugrasztó gomba: aki fölülről ráesik, azt mindig ugyanolyan magasra dobja fel, akárhonnan érkezett.
/// Minden mozgó testre hat, nem csak a hősre. A trigger collider a kalap tetején legyen.
/// </summary>
public class BounceMushroom : MonoBehaviour
{
    [Tooltip("Ilyen magasra dob, unitban (a GDD szerint 6).")]
    [SerializeField] private float _height = 6f;

    [Tooltip("Csak azt dobja fel, aki legalább ilyen gyorsan (unit/másodperc) esik: aki mellette elsétál, azt nem.")]
    [SerializeField] private float _minFallSpeed = 1f;

    [Header("Látvány és hang")]
    [Tooltip("A gomba képét tartó gyerekobjektum: ezt lapítjuk össze egy pillanatra.")]
    [SerializeField] private Transform _visual;

    [Tooltip("Ekkorára lapul az érkezéskor (szélesség, magasság).")]
    [SerializeField] private Vector2 _squash = new Vector2(1.25f, 0.6f);

    [Tooltip("Ilyen gyorsan nyeri vissza az alakját.")]
    [SerializeField] private float _recoverSpeed = 4f;

    [Tooltip("A dobás hangja (ugyanezen az objektumon lévő AudioSource).")]
    [SerializeField] private AudioSource _source;

    private void Update()
    {
        _visual.localScale = Vector3.MoveTowards(_visual.localScale, Vector3.one, _recoverSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;

        if (body == null || body.linearVelocityY > -_minFallSpeed)
        {
            return;
        }

        // Mekkora kezdősebesség kell ekkora magassághoz? v² = 2 · g · h, ahol g a testre ható gravitáció.
        float gravity = -Physics2D.gravity.y * body.gravityScale;
        body.linearVelocityY = Mathf.Sqrt(2f * gravity * _height);

        _visual.localScale = new Vector3(_squash.x, _squash.y, 1f);
        _source.Play();
    }
}
