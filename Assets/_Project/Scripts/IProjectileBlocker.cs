using UnityEngine;

/// <summary>
/// Aki ezt megvalósítja, az meg tud állítani egy lövedéket, mielőtt az sebezne (pajzs, később varázsfal).
/// A lövedék kérdez, a célpont dönt: a lövedéknek nem kell tudnia, ki az, és mitől függ a válasza.
/// </summary>
public interface IProjectileBlocker
{
    /// <summary>Igaz, ha a lövedéket megállította: ilyenkor nem jár sebzés.</summary>
    /// <param name="hitPosition">A lövedék helye a találat pillanatában (világkoordináta).</param>
    bool TryBlock(Vector2 hitPosition);
}
