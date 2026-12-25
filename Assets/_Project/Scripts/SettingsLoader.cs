using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Induláskor érvényre juttatja az elmentett beállításokat: a hangerőket és az átkötött gombokat.
/// Minden olyan jelenetbe kell egy, amellyel a játék indulhat: a főmenübe (MenuCanvas) és a felület jelenetébe (GameManager).
/// </summary>
public class SettingsLoader : MonoBehaviour
{
    [Tooltip("A játék hangkeverője (MainMixer).")]
    [SerializeField] private AudioMixer _mixer;

    // Start, és nem Awake vagy OnEnable: a Unity leírása szerint a keverő SetFloat metódusa azokban még nem megbízható.
    private void Start()
    {
        GameSettings.ApplyVolume(_mixer, GameSettings.MusicVolume);
        GameSettings.ApplyVolume(_mixer, GameSettings.SoundVolume);
        GameSettings.LoadBindings();
    }
}
