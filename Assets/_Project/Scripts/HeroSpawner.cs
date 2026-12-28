using UnityEngine;

/// <summary>
/// A pálya kezdőpontja: ide teszi a kiválasztott hőst, és megadja a kamera célpontjának.
/// A pályákon a kész hős helyére kerül.
/// </summary>
// A többi script az Awake és a Start metódusában már keresheti a hőst, ezért ennek kell elsőként lefutnia.
[DefaultExecutionOrder(-100)]
public class HeroSpawner : MonoBehaviour
{
    [Tooltip("Ő jön, ha a pályát közvetlenül a szerkesztőből indítjuk, menü nélkül.")]
    [SerializeField] private HeroData _defaultHero;

    [Tooltip("Ez a pont megy a hőssel, a FollowCamera pedig ezzel a ponttal (CameraTarget).")]
    [SerializeField] private CameraTarget _cameraTarget;

    private void Awake()
    {
        HeroData hero = GameSession.Hero;

        if (hero == null)
        {
            hero = _defaultHero;
        }

        GameObject player = Instantiate(hero.Prefab, transform.position, Quaternion.identity);
        _cameraTarget.SetHero(player);
    }

    // A Scene nézetben is látszódjon, honnan indul a hős.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position + Vector3.up, new Vector3(1f, 2f, 0f));
    }
}
