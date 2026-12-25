using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

/// <summary>
/// Egy hangerő csúszkája: megnyitáskor az elmentett értéket mutatja, húzáskor menti és rögtön be is állítja az újat.
/// Az Options panel hangerősoraira való.
/// </summary>
public class VolumeSlider : MonoBehaviour
{
    [Tooltip("A játék hangkeverője (MainMixer).")]
    [SerializeField] private AudioMixer _mixer;

    [Tooltip("A keverő felkínált paraméterének neve: MusicVolume vagy SoundVolume.")]
    [SerializeField] private string _parameter = GameSettings.MusicVolume;

    [Tooltip("A sor csúszkája (0 és 1 között).")]
    [SerializeField] private Slider _slider;

    [Tooltip("A százalékot mutató szöveg a csúszka mellett.")]
    [SerializeField] private TMP_Text _valueLabel;

    private void OnEnable()
    {
        float volume = GameSettings.GetVolume(_parameter);

        // A sima _slider.value = volume; meghívná a Change metódust is, pedig a játékos nem nyúlt semmihez.
        _slider.SetValueWithoutNotify(volume);
        ShowValue(volume);
    }

    /// <summary>A csúszka On Value Changed eseménye hívja.</summary>
    public void Change(float volume)
    {
        GameSettings.SetVolume(_mixer, _parameter, volume);
        ShowValue(volume);
    }

    private void ShowValue(float volume)
    {
        _valueLabel.text = $"{Mathf.RoundToInt(volume * 100f)}%";
    }
}
