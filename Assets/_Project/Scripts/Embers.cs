using System;
using UnityEngine;

/// <summary>
/// Töltetek (embers): a hős legerősebb képességének ára. Nem töltődik magától: harccal kell megszerezni,
/// és egyszerre csak néhány lehet a hősnél. Eseménnyel jelzi, ha a számuk megváltozott.
/// A hős GameObjectjére való.
/// </summary>
public class Embers : MonoBehaviour
{
    [Tooltip("Legfeljebb ennyi töltet lehet a hősnél (a GDD szerint 3).")]
    [SerializeField] private int _maxEmbers = 3;

    [Tooltip("Ennyi töltettel indul a hős.")]
    [SerializeField] private int _startEmbers = 0;

    private int _currentEmbers;

    /// <summary>Minden változás után szól: szerzéskor és költéskor is.</summary>
    public event Action EmbersChanged;

    public int CurrentEmbers => _currentEmbers;
    public int MaxEmbers => _maxEmbers;

    private void Awake()
    {
        _currentEmbers = Mathf.Min(_startEmbers, _maxEmbers);
    }

    /// <summary>
    /// Hozzáad ennyi töltetet, de a maximumnál több nem lehet: ami nem fér el, elvész.
    /// </summary>
    public void Add(int amount)
    {
        int newValue = Mathf.Min(_currentEmbers + amount, _maxEmbers);

        if (newValue == _currentEmbers)
        {
            return;
        }

        _currentEmbers = newValue;
        OnEmbersChanged();
    }

    /// <summary>
    /// Megpróbál elkölteni ennyi töltetet. Ha nincs elég, semmit nem von le, és hamisat ad vissza.
    /// </summary>
    public bool TrySpend(int amount)
    {
        if (_currentEmbers < amount)
        {
            return false;
        }

        _currentEmbers -= amount;
        OnEmbersChanged();
        return true;
    }

    /// <summary>
    /// A töltetek számát a megadott értékre állítja (pályaváltás után, a megőrzött adatokból). A maximumnál több itt sem lehet.
    /// </summary>
    public void Set(int embers)
    {
        _currentEmbers = Mathf.Clamp(embers, 0, _maxEmbers);
        OnEmbersChanged();
    }

    private void OnEmbersChanged()
    {
        EmbersChanged?.Invoke();
    }
}
