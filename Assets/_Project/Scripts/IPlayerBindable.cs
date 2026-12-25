using UnityEngine;

/// <summary>
/// Aki ezt megvalósítja, annak a hősre van szüksége, de egy másik jelenetben él, ezért az Inspectorban nem lehet
/// ráhúzni semmit. A hőst futás közben kapja meg: a PlayerBinder keresi meg, és ő hívja a Bind metódust.
/// </summary>
public interface IPlayerBindable
{
    /// <summary>Megkapja a hőst. Itt kell eltenni a szükséges componentjeit, és feliratkozni az eseményeikre.</summary>
    void Bind(GameObject player);
}
