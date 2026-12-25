using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Az íj: az Attack gomb lenyomására a hős felhúzza, az elengedésére lő. Minél tovább húzza, annál gyorsabb
/// és erősebb a nyíl. Húzás közben a talajon áll, a levegőben megtartja a lendületét; ha megsebzik, a lövés elmarad.
/// A mozdulat az Animator IsDrawing paraméterét követi (Draw és Release állapot az Actions rétegen).
/// A hős GameObjectjére való, a PlayerMelee helyett.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Health))]
public class PlayerBow : HeroAction
{
    [Tooltip("A kilőtt nyíl prefabja.")]
    [SerializeField] private Arrow _arrowPrefab;

    [Tooltip("Hol jelenik meg a nyíl a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _arrowOffset = new Vector2(1f, 1.2f);

    [Header("Felhúzás")]
    [Tooltip("Ennyi másodpercnél hamarabb nem indul el a nyíl: ennyi, amíg a hős az ideghez illeszti.")]
    [SerializeField] private float _minDrawTime = 0.2f;

    [Tooltip("Ennyi másodperc alatt húzza fel egészen. A Draw clipen ekkor villan meg a nyílhegy.")]
    [SerializeField] private float _fullDrawTime = 0.8f;

    [Header("A leggyengébb és a legerősebb lövés")]
    [Tooltip("A nyíl kezdősebessége unit/másodpercben: X a leggyengébb, Y a legerősebb lövésnél.")]
    [SerializeField] private Vector2 _speedRange = new Vector2(12f, 24f);

    [Tooltip("A nyíl sebzése: X a leggyengébb, Y a legerősebb lövésnél.")]
    [SerializeField] private Vector2Int _damageRange = new Vector2Int(1, 4);

    private PlayerMovement _movement;
    private Health _health;
    private InputAction _attackAction;

    private bool _isDrawing;

    // Hány másodperce húzza.
    private float _drawTime;

    protected override void Awake()
    {
        base.Awake();
        _movement = GetComponent<PlayerMovement>();
        _health = GetComponent<Health>();
        _attackAction = InputSystem.actions.FindAction("Attack");
    }

    private void OnEnable()
    {
        _health.Damaged += Health_Damaged;
    }

    private void OnDisable()
    {
        _health.Damaged -= Health_Damaged;
        StopDrawing();
    }

    private void Update()
    {
        if (_isDrawing)
        {
            ContinueDrawing();
        }
        else if (_attackAction.WasPressedThisFrame() && IsFree() && TryPay())
        {
            StartDrawing();
        }
    }

    private void StartDrawing()
    {
        _isDrawing = true;
        _drawTime = 0f;
        _movement.GroundSpeedFactor = 0f;
        Animator.SetBool("IsDrawing", true);
    }

    private void ContinueDrawing()
    {
        _drawTime += Time.deltaTime;

        // Szünetben a Player akciócsoport ki van kapcsolva, ezért a gomb elengedettnek látszik.
        // Ilyenkor nem döntünk semmiről: a hős tovább tartja az íjat.
        if (!_attackAction.enabled)
        {
            return;
        }

        // Az IsPressed azt nézi, le van-e nyomva a gomb MOST, nem azt, hogy ebben a képkockában engedték-e el.
        // Így az a játékos is lő, aki a legrövidebb idő letelte előtt elengedte.
        if (!_attackAction.IsPressed() && _drawTime >= _minDrawTime)
        {
            Shoot();
            StopDrawing();
        }
    }

    private void Shoot()
    {
        // 0: éppen csak felhúzta, 1: egészen. A kettő között arányosan.
        float power = Mathf.InverseLerp(_minDrawTime, _fullDrawTime, _drawTime);
        float speed = Mathf.Lerp(_speedRange.x, _speedRange.y, power);
        int damage = Mathf.RoundToInt(Mathf.Lerp(_damageRange.x, _damageRange.y, power));

        Arrow arrow = Instantiate(_arrowPrefab, GetFrontPoint(_arrowOffset), Quaternion.identity);
        arrow.Launch(new Vector2(Direction * speed, 0f), damage, power >= 1f);
    }

    // Lövés, sérülés és halál után is ez fut le: a hős újra szabadon mozoghat.
    private void StopDrawing()
    {
        if (!_isDrawing)
        {
            return;
        }

        _isDrawing = false;
        _movement.GroundSpeedFactor = 1f;
        Animator.SetBool("IsDrawing", false);
    }

    private void Health_Damaged(Vector2 sourcePosition)
    {
        StopDrawing();
    }

    // A Scene nézetben megmutatja, hol jelenik meg a nyíl.
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(GetFrontPoint(_arrowOffset), 0.1f);
    }
}
