using System;
using UnityEngine;

/// <summary>
/// Erszény: a hős érméit számolja, és eseménnyel szól, ha a számuk megváltozott.
/// Az érme nem foglal rekeszt a táskában, ezért nem az Inventory tartja számon. A hős GameObjectjére való.
/// </summary>
public class Wallet : MonoBehaviour
{
    private int _coins;

    /// <summary>Minden változás után szól.</summary>
    public event Action CoinsChanged;

    public int Coins => _coins;

    public void Add(int amount)
    {
        _coins += amount;
        OnCoinsChanged();
    }

    /// <summary>Az érmék számát a megadott értékre állítja (pályaváltás után, a megőrzött adatokból).</summary>
    public void Set(int coins)
    {
        _coins = coins;
        OnCoinsChanged();
    }

    private void OnCoinsChanged()
    {
        CoinsChanged?.Invoke();
    }
}
