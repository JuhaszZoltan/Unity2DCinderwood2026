using UnityEngine;

/// <summary>
/// Hangot ad a sérüléshez és a halálhoz: feliratkozik a saját GameObjectjén lévő Health eseményeire.
/// Bármire rátehető, amin Health van: a hősre, az ellenségekre, a ládára.
/// A hangot nem saját AudioSource szólaltatja meg, hanem egy külön létrehozott OneShotSound,
/// mert a halál pillanatában ez a GameObject megszűnhet, és vele a rajta szóló hang is elnémulna.
/// </summary>
[RequireComponent(typeof(Health))]
public class HealthSounds : MonoBehaviour
{
    [Tooltip("Sérüléskor szól (ha a találat nem halálos).")]
    [SerializeField] private AudioClip _hurt;

    [Tooltip("Halálkor szól.")]
    [SerializeField] private AudioClip _death;

    [Tooltip("A hangot megszólaltató prefab (OneShotSound).")]
    [SerializeField] private OneShotSound _soundPrefab;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.Damaged += Health_Damaged;
        _health.Died += Health_Died;
    }

    private void OnDisable()
    {
        _health.Damaged -= Health_Damaged;
        _health.Died -= Health_Died;
    }

    private void Health_Damaged(Vector2 sourcePosition)
    {
        Play(_hurt);
    }

    private void Health_Died()
    {
        Play(_death);
    }

    private void Play(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        OneShotSound sound = Instantiate(_soundPrefab, transform.position, Quaternion.identity);
        sound.Play(clip);
    }
}
