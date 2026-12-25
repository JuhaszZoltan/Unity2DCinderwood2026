using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Nyílzápor: a Burst akcióra a hős egyszerre több nyilat lő ki, legyezőszerűen. Az ára egy töltet.
/// A nyilakat a mozdulat clipjének Animation Eventje hozza létre (ReleaseVolley).
/// A hős GameObjectjére való, a PlayerBurst helyett.
/// </summary>
public class PlayerVolley : HeroAction
{
    [Tooltip("A kilőtt nyíl prefabja.")]
    [SerializeField] private Arrow _arrowPrefab;

    [Tooltip("Hol jelennek meg a nyilak a hős talpához képest, ha a hős jobbra néz (unit). Balra nézve az X tükröződik.")]
    [SerializeField] private Vector2 _arrowOffset = new Vector2(1f, 1.2f);

    [Tooltip("Ennyi nyíl indul egyszerre.")]
    [Min(2)]
    [SerializeField] private int _arrowCount = 5;

    [Tooltip("A legyező nyílása fokban: ennyi a szög az első és az utolsó nyíl között.")]
    [SerializeField] private float _spread = 40f;

    [Tooltip("A legyező közepe ennyi fokkal mutat a vízszintes fölé.")]
    [SerializeField] private float _tilt = 10f;

    [Tooltip("A nyilak kezdősebessége unit/másodpercben.")]
    [SerializeField] private float _speed = 20f;

    [Tooltip("Ennyi életpontot vesz le egy nyíl.")]
    [SerializeField] private int _damage = 2;

    private InputAction _burstAction;

    protected override void Awake()
    {
        base.Awake();
        _burstAction = InputSystem.actions.FindAction("Burst");
    }

    private void Update()
    {
        if (_burstAction.WasPressedThisFrame() && IsFree() && TryPay())
        {
            // Az íjásznál az Attack trigger a nyílzápor mozdulatát indítja: a clipet az Override Controller cseréli.
            Animator.SetTrigger("Attack");
        }
    }

    /// <summary>
    /// Kilövi a nyilakat. Nem a kód hívja, hanem a mozdulat clipjének Animation Eventje.
    /// </summary>
    public void ReleaseVolley()
    {
        Vector2 position = GetFrontPoint(_arrowOffset);

        // A legalsó nyíl szöge, és két szomszédos nyíl között a különbség.
        float angle = _tilt - _spread / 2f;
        float step = _spread / (_arrowCount - 1);

        for (int i = 0; i < _arrowCount; i++)
        {
            // Az elforgatás és a vektor szorzata: a jobbra mutató irány, ennyi fokkal elfordítva.
            Vector2 direction = Quaternion.Euler(0f, 0f, angle) * Vector2.right;
            direction.x *= Direction;

            Arrow arrow = Instantiate(_arrowPrefab, position, Quaternion.identity);
            arrow.Launch(direction * _speed, _damage, false);

            angle += step;
        }
    }
}
