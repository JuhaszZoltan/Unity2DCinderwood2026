using System;
using UnityEngine;

/// <summary>
/// Egy képesség ára és üteme: mennyi manába vagy hány töltetbe kerül, és mennyit kell várni két használat között.
/// Azt nem tudja, mit csinál a képesség (ütés, tűzgolyó, parázsrobbanás): azt a hős scriptjei végzik el,
/// miután a TryUse igazat adott. A képességsáv ikonja is innen olvassa ki, mit rajzoljon.
/// A hős egy-egy gyerekobjektumára való, képességenként egy; a manát és a tölteteket a szülőn keresi.
/// </summary>
public class Ability : MonoBehaviour
{
    [Tooltip("A képességsáv ikonja ehhez a képességhez.")]
    [SerializeField] private Sprite _icon;

    [Tooltip("Várakozási idő két használat között, másodpercben.")]
    [SerializeField] private float _cooldown = 0.5f;

    [Tooltip("Ennyi manába kerül egy használat. 0: nem kerül manába.")]
    [SerializeField] private int _manaCost = 0;

    [Tooltip("Ennyi töltetbe kerül egy használat. 0: nem kerül töltetbe.")]
    [SerializeField] private int _emberCost = 0;

    private Mana _mana;
    private Embers _embers;

    // A játék órája (Time.time) szerinti időpont, amikortól a képesség újra használható.
    private float _readyTime;

    /// <summary>Akkor szól, amikor a játékos használni próbálta, de nem tudta megfizetni.</summary>
    public event Action Denied;

    public Sprite Icon => _icon;
    public bool IsOnCooldown => Time.time < _readyTime;

    /// <summary>
    /// A hátralévő várakozás aránya: közvetlenül a használat után 1, a végén 0.
    /// </summary>
    public float CooldownFraction
    {
        get
        {
            if (_cooldown <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01((_readyTime - Time.time) / _cooldown);
        }
    }

    /// <summary>Van-e most elég mana és töltet egy használatra.</summary>
    public bool CanAfford
    {
        get
        {
            if (_manaCost > 0 && (_mana == null || _mana.CurrentMana < _manaCost))
            {
                return false;
            }

            if (_emberCost > 0 && (_embers == null || _embers.CurrentEmbers < _emberCost))
            {
                return false;
            }

            return true;
        }
    }

    private void Awake()
    {
        _mana = GetComponentInParent<Mana>();
        _embers = GetComponentInParent<Embers>();
    }

    /// <summary>
    /// Megpróbálja használni a képességet. Ha lehet, levonja az árát, elindítja a várakozást, és igazat ad vissza:
    /// a hívó ekkor hajtja végre magát a képességet. Ha nem lehet, semmi nem változik.
    /// </summary>
    public bool TryUse()
    {
        // Várakozás közben a gombnyomás egyszerűen elvész: az ikon úgyis mutatja, mennyi van hátra.
        if (IsOnCooldown)
        {
            return false;
        }

        if (!CanAfford)
        {
            OnDenied();
            return false;
        }

        if (_manaCost > 0)
        {
            _mana.TrySpend(_manaCost);
        }

        if (_emberCost > 0)
        {
            _embers.TrySpend(_emberCost);
        }

        _readyTime = Time.time + _cooldown;
        return true;
    }

    private void OnDenied()
    {
        Denied?.Invoke();
    }
}
