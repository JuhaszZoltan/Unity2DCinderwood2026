/// <summary>
/// Egy rekesz tartalma a táskában: melyik tárgy, és hány darab van belőle.
/// Egyszerű C# osztály, nem component és nem asset: a táska (Inventory) hozza létre a new szóval.
/// </summary>
public class ItemStack
{
    public ItemStack(ItemData item, int count)
    {
        Item = item;
        Count = count;
    }

    // A köteg tárgya később nem cserélhető, ezért csak olvasható.
    public ItemData Item { get; }

    public int Count { get; set; }
}
