using Unity.Scripting.LifecycleManagement;
using UnityEngine;

/// <summary>
/// A zene nem szakad meg a jelenet cseréjekor: ez a GameObject átkerül a meg nem semmisülő objektumok közé.
/// Mivel minden pályán ott van a saját Music objektuma, a később érkező példány megszünteti magát:
/// így mindig pontosan egy zene szól. A jelenet gyökerében álló Music objektumra való.
/// </summary>
public partial class PersistentMusic : MonoBehaviour
{
    // Az első példány, amelyik megmaradt. Statikus: minden példány ugyanazt látja.
    // Az attribútum miatt a Unity a Play mód minden indításakor üresre állítja (ezért partial az osztály).
    [AutoStaticsCleanup]
    private static PersistentMusic _instance;

    private void Awake()
    {
        if (_instance != null)
        {
            // Már szól a zene: erre a példányra nincs szükség.
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
