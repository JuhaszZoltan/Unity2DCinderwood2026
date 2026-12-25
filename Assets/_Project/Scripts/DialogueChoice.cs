using System;
using UnityEngine;

/// <summary>
/// Egy válasz a párbeszédben: a gomb felirata, mikor választható, és mi következik utána.
/// Sima C# osztály, nem asset: a DialogueNode tömbjében él, ezért kell rá a [Serializable] attribútum.
/// </summary>
[Serializable]
public class DialogueChoice
{
    [Tooltip("A gomb felirata: amit a hős mond.")]
    [SerializeField] private string _label;

    [Tooltip("Ha ki van töltve, a válasz csak akkor látszik, ha a hősnél van ilyen tárgy.")]
    [SerializeField] private ItemData _requiredItem;

    [Tooltip("Ha be van pipálva, a hős ezzel a válasszal oda is adja a tárgyat.")]
    [SerializeField] private bool _handsOver;

    [Tooltip("A következő csomópont. Ha üres, a válasz befejezi a beszélgetést.")]
    [SerializeField] private DialogueNode _next;

    public string Label => _label;
    public ItemData RequiredItem => _requiredItem;
    public bool HandsOver => _handsOver;
    public DialogueNode Next => _next;

    /// <summary>Igaz, ha a hős ezt most mondhatja: nincs feltétele, vagy nála van a kért tárgy.</summary>
    public bool IsAvailable(Inventory inventory)
    {
        return _requiredItem == null || inventory.CountOf(_requiredItem) > 0;
    }
}
