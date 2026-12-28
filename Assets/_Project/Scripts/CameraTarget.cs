using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// A kamera célpontja: a FollowCamera ezt a pontot követi, nem közvetlenül a hőst.
/// Vízszintesen mindig a hőssel megy. Függőlegesen ahhoz a szinthez igazodik, amelyen a hős utoljára állt:
/// egy ugrás ezért nem mozdítja meg a képet, földet érés után pedig a kép mindig ugyanoda áll vissza.
/// Eséskor és hosszabb guggoláskor lejjebb megy, hogy látszódjon, mi van a hős alatt.
/// Üres GameObjectre való, a jelenet gyökerében; a hőst a HeroSpawner adja meg neki.
/// </summary>
// A sorrend: a hős képe már a helyén van, a Cinemachine Brain (100) viszont csak ezután számolja ki a kamerát.
[DefaultExecutionOrder(50)]
public class CameraTarget : MonoBehaviour
{
    [Tooltip("Az a kamera, amely ezt a pontot követi (FollowCamera).")]
    [SerializeField] private CinemachineCamera _camera;

    [Header("Szint")]
    [Tooltip("A kép közepe ennyivel van a fölött a talaj fölött (unit), amelyen a hős áll.")]
    [SerializeField] private float _height = 2f;

    [Tooltip("Ennyit emelkedhet a hős a szintje fölé, mielőtt a kép elindul utána (unit). Legyen nagyobb egy ugrásnál (3,2).")]
    [SerializeField] private float _freeRise = 4f;

    [Header("Lefelé nézés")]
    [Tooltip("Eséskor legfeljebb ennyivel megy lejjebb a kép (unit). Kis lépcsőnél kevesebbel: sosem többel, mint amennyit a hős esett.")]
    [SerializeField] private float _fallLook = 2f;

    [Tooltip("Guggoláskor ennyivel megy lejjebb a kép (unit).")]
    [SerializeField] private float _crouchLook = 3f;

    [Tooltip("Ennyi ideig (másodperc) kell guggolni, mielőtt a kép elindul lefelé. Aki csak egy lövés elől bukik le, annál ne mozduljon.")]
    [SerializeField] private float _crouchDelay = 0.4f;

    [Header("Simítás")]
    [Tooltip("Körülbelül ennyi idő alatt ér a kép az új magasságába (másodperc).")]
    [SerializeField] private float _smoothTime = 0.25f;

    [Tooltip("Ugyanez eséskor. Kisebb, hogy a kép ne maradjon le a zuhanó hős mögött.")]
    [SerializeField] private float _fallSmoothTime = 0.15f;

    private PlayerMovement _movement;
    private PlayerCrouch _crouch;

    // Annak a talajnak a magassága, amelyen a hős utoljára állt.
    private float _groundHeight;

    // Amihez a kép igazodik. Többnyire a talaj magassága, de az eső és a nagyon magasra jutó hős magával viszi.
    private float _level;

    private float _crouchTimer;

    // A SmoothDamp ebben tartja számon, milyen gyorsan mozog éppen a pont.
    private float _velocity;

    // Hamis, amíg a pont nem került a hőshöz: az első képkockában odaugrik, utána már csak siklik.
    private bool _isPlaced;

    /// <summary>Megadja, melyik hőst kövesse a kamera. A HeroSpawner hívja, amikor a hős megszületik.</summary>
    public void SetHero(GameObject hero)
    {
        _movement = hero.GetComponent<PlayerMovement>();
        _crouch = hero.GetComponent<PlayerCrouch>();
        _isPlaced = false;
    }

    // LateUpdate: ekkorra a hős ebben a képkockában már a végleges helyén van.
    private void LateUpdate()
    {
        if (_movement == null)
        {
            return;
        }

        Vector2 hero = _movement.transform.position;

        if (!_isPlaced)
        {
            Place(hero);
            return;
        }

        bool isFalling = UpdateLevel(hero.y);
        float target = _level + _height - GetLookDown(isFalling);
        float smoothTime = _smoothTime;

        if (isFalling)
        {
            smoothTime = _fallSmoothTime;
        }

        float height = Mathf.SmoothDamp(transform.position.y, target, ref _velocity, smoothTime);
        transform.position = new Vector2(hero.x, height);
    }

    // Az első képkocka: a hős most született meg, a pálya elején vagy egy ellenőrzőponton. Ide ugrani kell, nem odasiklani.
    private void Place(Vector2 hero)
    {
        _isPlaced = true;
        _groundHeight = hero.y;
        _level = hero.y;
        _velocity = 0f;
        transform.position = new Vector2(hero.x, hero.y + _height);

        // A Cinemachine is felejtse el, hol volt a kamera az előző képkockában: így csillapítás nélkül áll a helyére.
        _camera.PreviousStateIsValid = false;
    }

    // Eldönti, melyik szinthez igazodjon a kép. Igazat ad vissza, ha a hős az utolsó talaja alá esik.
    private bool UpdateLevel(float heroHeight)
    {
        if (_movement.IsGrounded)
        {
            _groundHeight = heroHeight;
            _level = heroHeight;
            return false;
        }

        // A hős lejjebb van a szintnél: lelépett valahonnan, vagy elvétette a platformot. Vele megyünk.
        if (heroHeight < _level)
        {
            _level = heroHeight;
            return true;
        }

        // Ugrás közben a szint marad. Akit viszont egy ugrasztó gomba dob fel, az kirepülne a képből.
        if (heroHeight > _level + _freeRise)
        {
            _level = heroHeight - _freeRise;
        }

        return false;
    }

    // Mennyivel nézzen lejjebb a kép (unit)?
    private float GetLookDown(bool isFalling)
    {
        if (_crouch.IsCrouching)
        {
            _crouchTimer += Time.deltaTime;
        }
        else
        {
            _crouchTimer = 0f;
        }

        // Esés közben a szint maga a hős magassága, ezért a különbség az, amennyit eddig esett.
        if (isFalling)
        {
            return Mathf.Clamp(_groundHeight - _level, 0f, _fallLook);
        }

        if (_crouchTimer > _crouchDelay)
        {
            return _crouchLook;
        }

        return 0f;
    }
}
