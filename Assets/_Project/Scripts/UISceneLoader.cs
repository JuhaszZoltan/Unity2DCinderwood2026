using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// A pálya mellé betölti a felület jelenetét (HUD, panelek, GameManager, EventSystem).
/// Minden pályán egy GameObjectre való (Level).
/// </summary>
public class UISceneLoader : MonoBehaviour
{
    [Tooltip("A felület jelenetének neve, pontosan úgy, ahogy a Scene Listben szerepel.")]
    [SerializeField] private string _uiScene = "UI";

    private void Awake()
    {
        // Ha a szerkesztőben a UI jelenet is nyitva van a pálya mellett, már nem kell betölteni.
        if (SceneManager.GetSceneByName(_uiScene).IsValid())
        {
            return;
        }

        SceneManager.LoadScene(_uiScene, LoadSceneMode.Additive);
    }

    // A Restart az aktív jelenetet tölti újra, és annak a pályának kell lennie. A szerkesztőben a UI jelenet is lehet az aktív.
    // Start, és nem Awake: ott a pálya még nincs teljesen betöltve, és betöltetlen jelenet nem lehet aktív.
    private void Start()
    {
        SceneManager.SetActiveScene(gameObject.scene);
    }
}
