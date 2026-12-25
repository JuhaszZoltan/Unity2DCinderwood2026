using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Guggolás: amíg a játékos lefelé nyomja az irányt, a talajon álló hős összehúzza magát. Az alacsonyabb kapszulával
/// befér az alacsony járatokba, lassabban megy, és minden támadása lejjebbről indul. Csak ott áll fel, ahol elfér.
/// A PlayerMovement szól neki a fizika minden lépésében (Refresh), és tőle kérdezi, mennyivel megy lassabban.
/// A képet az Animator két szinkronizált rétege adja: guggolva ezek takarják el az álló mozdulatokat.
/// A hős GameObjectjére való.
/// </summary>
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent(typeof(Animator))]
public class PlayerCrouch : MonoBehaviour
{
    // Az Animator két guggoló rétegének sorszáma (0: Base Layer, 1: Actions).
    private const int CrouchLayer = 2;
    private const int CrouchActionsLayer = 3;

    // A fej fölött vizsgált téglalap ennyivel keskenyebb a kapszulánál (unit), hogy a fal ne számítson mennyezetnek.
    private const float WallGap = 0.1f;

    [Tooltip("A kapszula magassága guggolva (unit). Állva annyi, amennyi a Capsule Collider 2D-n be van állítva.")]
    [SerializeField] private float _height = 1.3f;

    [Tooltip("Guggolva a futás sebessége ennyiszeres (0.4 = a 40 százaléka).")]
    [Range(0.1f, 1f)]
    [SerializeField] private float _crouchSpeed = 0.4f;

    [Tooltip("Ennyire kell lefelé nyomni az irányt (0 és 1 között). Oldalt futás közben a kar kicsit mindig elhajlik: attól még ne guggoljon.")]
    [Range(0.1f, 1f)]
    [SerializeField] private float _minDownInput = 0.6f;

    [Tooltip("Mely layerek állják útját a felállásnak: ugyanazok, amelyek talajnak számítanak (Default és Ground).")]
    [SerializeField] private LayerMask _ceilingLayer;

    private CapsuleCollider2D _collider;
    private Animator _animator;
    private InputAction _moveAction;

    // Az álló kapszula: innen tudjuk, mihez kell visszatérni.
    private Vector2 _standingSize;
    private Vector2 _standingOffset;

    private ContactFilter2D _ceilingFilter;

    // Ide kerülnek a fej fölött talált colliderek. Egyetlen lista van, a keresés minden lépésben újratölti.
    private readonly List<Collider2D> _ceilingHits = new List<Collider2D>();

    /// <summary>Igaz, amíg a hős guggol.</summary>
    public bool IsCrouching { get; private set; }

    /// <summary>A futás sebességének szorzója: állva 1.</summary>
    public float SpeedFactor
    {
        get
        {
            if (IsCrouching)
            {
                return _crouchSpeed;
            }

            return 1f;
        }
    }

    /// <summary>Ennyivel alacsonyabb most a hős (unit): állva 0. Ennyivel lejjebbről indulnak a támadások.</summary>
    public float HeightLoss
    {
        get
        {
            if (IsCrouching)
            {
                return _standingSize.y - _height;
            }

            return 0f;
        }
    }

    private void Awake()
    {
        _collider = GetComponent<CapsuleCollider2D>();
        _animator = GetComponent<Animator>();
        _moveAction = InputSystem.actions.FindAction("Move");

        _standingSize = _collider.size;
        _standingOffset = _collider.offset;

        _ceilingFilter.SetLayerMask(_ceilingLayer);
        _ceilingFilter.useTriggers = false;
    }

    /// <summary>
    /// Eldönti, guggol-e a hős. A PlayerMovement hívja a fizika minden lépésében, miután megnézte a talajt.
    /// </summary>
    /// <param name="isGrounded">Talajon áll-e a hős. A levegőben nem lehet leguggolni.</param>
    public void Refresh(bool isGrounded)
    {
        // Állapotot olvasunk, nem egy pillanatot: ezért itt, a FixedUpdate ütemében sem maradhat ki semmi.
        bool isDownHeld = _moveAction.ReadValue<Vector2>().y < -_minDownInput;

        if (isGrounded && isDownHeld)
        {
            SetCrouching(true);
        }
        else if (CanStand())
        {
            SetCrouching(false);
        }
    }

    /// <summary>Van-e elég hely a hős feje fölött ahhoz, hogy álljon. Aki már áll, annak mindig van.</summary>
    public bool CanStand()
    {
        if (!IsCrouching)
        {
            return true;
        }

        // Azt a téglalapot nézzük, amelyet a hős csak állva foglal el: a guggoló kapszula tetejétől az álló kapszula tetejéig.
        float bottom = _collider.offset.y + _height / 2f;
        Vector2 center = transform.position;
        center.y += bottom + HeightLoss / 2f;
        Vector2 size = new Vector2(_standingSize.x - WallGap, HeightLoss);

        Physics2D.OverlapBox(center, size, 0f, _ceilingFilter, _ceilingHits);

        foreach (Collider2D ceiling in _ceilingHits)
        {
            // Az egyirányú platformon alulról át lehet jutni, ezért az nem mennyezet.
            if (!ceiling.usedByEffector)
            {
                return false;
            }
        }

        return true;
    }

    private void SetCrouching(bool isCrouching)
    {
        if (isCrouching == IsCrouching)
        {
            return;
        }

        IsCrouching = isCrouching;

        // Az alja a helyén marad: amennyivel alacsonyabb a kapszula, a közepe annak a felével kerül lejjebb.
        _collider.size = new Vector2(_standingSize.x, _standingSize.y - HeightLoss);
        _collider.offset = new Vector2(_standingOffset.x, _standingOffset.y - HeightLoss / 2f);

        float weight = 0f;

        if (isCrouching)
        {
            weight = 1f;
        }

        _animator.SetLayerWeight(CrouchLayer, weight);
        _animator.SetLayerWeight(CrouchActionsLayer, weight);
    }
}
