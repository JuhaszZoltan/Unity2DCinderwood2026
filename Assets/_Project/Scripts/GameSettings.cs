using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;

/// <summary>
/// A játékos beállításai: elmenti őket a gépre (PlayerPrefs), és érvényre juttatja a játékban.
/// Nem tárol semmit: az érték mindig a PlayerPrefs-ben van, ezért nem számít, melyik jelenetből kérdezik.
/// </summary>
public static class GameSettings
{
    /// <summary>A keverő (MainMixer) kitett paramétere, és egyben a mentés kulcsa.</summary>
    public const string MusicVolume = "MusicVolume";

    /// <summary>A keverő (MainMixer) kitett paramétere, és egyben a mentés kulcsa.</summary>
    public const string SoundVolume = "SoundVolume";

    private const string BindingsKey = "Bindings";
    private const string ShakeKey = "ScreenShake";

    // Ennél halkabbra nem megy a keverő: a 0.0001 éppen -80 dB.
    private const float SilentVolume = 0.0001f;

    /// <summary>Igaz, ha a kép megrázkódhat. Amíg a játékos nem nyúl hozzá, igen.</summary>
    // A PlayerPrefs nem ismeri az igaz-hamis értéket: 1 az igen, 0 a nem.
    public static bool IsShakeEnabled => PlayerPrefs.GetInt(ShakeKey, 1) == 1;

    public static void SetShake(bool isEnabled)
    {
        int value = 0;

        if (isEnabled)
        {
            value = 1;
        }

        PlayerPrefs.SetInt(ShakeKey, value);
    }

    /// <summary>Az elmentett hangerő 0 és 1 között. Ha még nincs mentve, 1: a játék úgy szól, ahogy megkeverted.</summary>
    public static float GetVolume(string parameter)
    {
        return PlayerPrefs.GetFloat(parameter, 1f);
    }

    /// <summary>Elmenti a hangerőt, és rögtön be is állítja.</summary>
    public static void SetVolume(AudioMixer mixer, string parameter, float volume)
    {
        PlayerPrefs.SetFloat(parameter, volume);
        ApplyVolume(mixer, parameter);
    }

    /// <summary>Az elmentett hangerőt beállítja a keverőn.</summary>
    public static void ApplyVolume(AudioMixer mixer, string parameter)
    {
        // A keverő decibelben mér, a csúszka 0 és 1 között. A fül is szorzatokban hall: a fele hangerő -6 dB, a tizede -20 dB.
        // A 0 logaritmusa mínusz végtelen volna, ezért alulról korlátozzuk.
        float volume = Mathf.Max(GetVolume(parameter), SilentVolume);
        mixer.SetFloat(parameter, Mathf.Log10(volume) * 20f);
    }

    /// <summary>Elmenti az átkötött gombokat.</summary>
    public static void SaveBindings()
    {
        PlayerPrefs.SetString(BindingsKey, InputSystem.actions.SaveBindingOverridesAsJson());
    }

    /// <summary>Visszatölti az átkötött gombokat. Ha nincs mentés, az eredeti kötések maradnak.</summary>
    public static void LoadBindings()
    {
        InputSystem.actions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(BindingsKey, ""));
    }

    /// <summary>Minden gombot az eredetire állít.</summary>
    public static void ResetBindings()
    {
        InputSystem.actions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(BindingsKey);
    }
}
