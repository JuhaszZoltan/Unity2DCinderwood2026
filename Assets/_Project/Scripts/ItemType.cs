/// <summary>
/// A tárgy fajtája: ebből tudja a játék, mit lehet vele kezdeni.
/// </summary>
public enum ItemType
{
    // Elhasználható: a gyorssáv gombjára elfogy, és hat (bájital).
    Consumable,

    // Kulcs: magától nem használható, egy zár kéri el.
    Key,

    // Küldetéstárgy: a pálya célja kéri majd (rúnaszilánk).
    Quest
}
