using UnityEngine;

/// <summary>
/// Összeköti a felületet a hőssel: induláskor megkeresi a hőst, és odaadja mindenkinek, aki kér belőle
/// (IPlayerBindable) ebben a jelenetben. Így a HUD egyetlen eleme sem tudja, melyik pályán van, és hogyan kell a hőst megtalálni.
/// Jelenetenként egy GameObjectre való (GameManager).
/// </summary>
public class PlayerBinder : MonoBehaviour
{
    // Start, és nem Awake: addigra a felület minden elemének lefutott az Awake metódusa.
    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player == null)
        {
            Debug.LogError("A PlayerBinder nem talál Player címkéjű GameObjectet: a HUD üres marad.", this);
            return;
        }

        // Csak ennek a jelenetnek a gyökereit járjuk be, a pályáét nem.
        foreach (GameObject root in gameObject.scene.GetRootGameObjects())
        {
            // A true miatt a kikapcsolt objektumokat is megtalálja: a panelek a játék elején nem látszanak.
            foreach (IPlayerBindable bindable in root.GetComponentsInChildren<IPlayerBindable>(true))
            {
                bindable.Bind(player);
            }
        }
    }
}
