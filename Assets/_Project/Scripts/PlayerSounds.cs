using UnityEngine;

/// <summary>
/// A hős mozgásának és támadásának hangjai: lépés, ugrás, földet érés, botsuhintás, varázslat.
/// A lépést, a suhintást és a varázslatot az animáció váltja ki (Animation Event),
/// az ugrást és a földet érést a PlayerMovement eseményei.
/// A hangok a hős saját AudioSource komponensén szólnak (PlayOneShot), ezért ugyanarra a GameObjectre való, mint az Animator.
/// A sérülés és a halál hangja nem itt van: azt a HealthSounds script adja.
/// </summary>
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(PlayerMovement))]
public class PlayerSounds : MonoBehaviour
{
    [Tooltip("Lépéshangok: minden lépésnél véletlenül választ közülük egyet.")]
    [SerializeField] private AudioClip[] _footsteps;

    [Tooltip("Elrugaszkodáskor szól.")]
    [SerializeField] private AudioClip _jump;

    [Tooltip("Földet éréskor szól.")]
    [SerializeField] private AudioClip _land;

    [Tooltip("A botütés suhintása.")]
    [SerializeField] private AudioClip _swing;

    [Tooltip("A tűzgolyó elindításakor szól.")]
    [SerializeField] private AudioClip _cast;

    private AudioSource _source;
    private PlayerMovement _movement;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
        _movement = GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        _movement.Jumped += PlayerMovement_Jumped;
        _movement.Landed += PlayerMovement_Landed;
    }

    private void OnDisable()
    {
        _movement.Jumped -= PlayerMovement_Jumped;
        _movement.Landed -= PlayerMovement_Landed;
    }

    /// <summary>
    /// Egy lépés hangja. Nem kódból hívjuk: a Player_Run clip Animation Eventje hívja meg
    /// azon a képkockán, amelyen a láb földet ér.
    /// </summary>
    public void PlayFootstep()
    {
        if (_footsteps.Length == 0)
        {
            return;
        }

        // Az egész számos Random.Range felső határa már nem jöhet ki: 4 elemnél az eredmény 0, 1, 2 vagy 3.
        int index = Random.Range(0, _footsteps.Length);
        Play(_footsteps[index]);
    }

    /// <summary>A bot suhintása. A Player_Attack clip Animation Eventje hívja meg a mozdulat elején.</summary>
    public void PlaySwing()
    {
        Play(_swing);
    }

    /// <summary>A varázslat hangja. A Player_Cast clip Animation Eventje hívja meg, amikor a tűzgolyó elindul.</summary>
    public void PlayCast()
    {
        Play(_cast);
    }

    private void PlayerMovement_Jumped()
    {
        Play(_jump);
    }

    private void PlayerMovement_Landed()
    {
        Play(_land);
    }

    private void Play(AudioClip clip)
    {
        // Ha az Inspectorban egy hang üresen maradt, a játék szóljon nélküle, ne álljon meg hibával.
        if (clip == null)
        {
            return;
        }

        // A PlayOneShot nem szakítja meg a forráson éppen szóló hangot: a lépés és az ugrás hangja egymásra szólhat.
        _source.PlayOneShot(clip);
    }
}
