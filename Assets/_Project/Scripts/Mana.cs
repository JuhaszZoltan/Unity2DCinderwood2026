using System;
using UnityEngine;

/// <summary>
/// Mana: a varázslatok ára (a harcosnál állóképesség: ugyanaz a script, más számokkal és színnel). Magától töltődik vissza, és eseménnyel jelzi, ha az értéke megváltozott.
/// Ugyanaz a minta, mint a Health: a script csak számol, azt pedig, hogy a változás hol látszik
/// (a HUD manacsíkján), a feliratkozók döntik el. A hős GameObjectjére való.
/// </summary>
public class Mana : MonoBehaviour
{
    [Tooltip("A legnagyobb mana; induláskor ennyi az aktuális is (a GDD szerint 50).")]
    [SerializeField] private int _maxMana = 50;

    [Tooltip("Ennyi mana töltődik vissza másodpercenként (a GDD szerint 5).")]
    [SerializeField] private float _regenPerSecond = 5f;

    [Tooltip("A HUD csíkjának színe ennél a hősnél.")]
    [SerializeField] private Color _barColor = new Color(0.25f, 0.5f, 0.95f);

    // Tört szám, mert a visszatöltés képkockánként csak néhány század manát ad.
    private float _currentMana;

    /// <summary>Minden változás után szól: költéskor és visszatöltés közben is.</summary>
    public event Action ManaChanged;

    public float CurrentMana => _currentMana;
    public int MaxMana => _maxMana;
    public Color BarColor => _barColor;

    private void Awake()
    {
        _currentMana = _maxMana;
    }

    private void Update()
    {
        if (_currentMana >= _maxMana)
        {
            return;
        }

        // A Mathf.Min gondoskodik róla, hogy a mana ne töltődjön a maximum fölé.
        _currentMana = Mathf.Min(_currentMana + _regenPerSecond * Time.deltaTime, _maxMana);
        OnManaChanged();
    }

    /// <summary>
    /// Megpróbál elkölteni ennyi manát. Ha nincs elég, semmit nem von le, és hamisat ad vissza.
    /// </summary>
    public bool TrySpend(int amount)
    {
        if (_currentMana < amount)
        {
            return false;
        }

        _currentMana -= amount;
        OnManaChanged();
        return true;
    }

    /// <summary>
    /// Megpróbál visszaadni ennyi manát (a maximum fölé nem megy). Ha a mana teli van, semmi nem változik, és hamisat ad vissza.
    /// </summary>
    public bool TryRestore(int amount)
    {
        if (_currentMana >= _maxMana)
        {
            return false;
        }

        _currentMana = Mathf.Min(_currentMana + amount, _maxMana);
        OnManaChanged();
        return true;
    }

    private void OnManaChanged()
    {
        ManaChanged?.Invoke();
    }
}
