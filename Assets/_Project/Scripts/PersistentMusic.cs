using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>
/// A zene nem szakad meg a jelenet cseréjekor: ez a GameObject átkerül a meg nem semmisülő objektumok közé.
/// Minden pályán ott van a saját Music objektuma. Ha a később érkező példány ugyanazt a számot hozza, megszünteti magát,
/// és a régi szól tovább; ha másikat, a régi adja át a helyét. Így mindig pontosan egy zene szól.
/// A jelenet gyökerében álló Music objektumra való.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public partial class PersistentMusic : MonoBehaviour
{
    // A példány, amelyik éppen szól. Statikus: minden példány ugyanazt látja.
    // Az attribútum miatt a Unity a Play mód minden indításakor üresre állítja (ezért partial az osztály).
    [AutoStaticsCleanup]
    private static PersistentMusic _instance;

    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();

        if (_instance != null)
        {
            if (_instance._source.resource == _source.resource)
            {
                // Ugyanez a szám már szól: erre a példányra nincs szükség.
                Destroy(gameObject);
                return;
            }

            // Ennek a pályának más zenéje van: a régi elhallgat, és a helyére ez a példány lép.
            Destroy(_instance.gameObject);
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
