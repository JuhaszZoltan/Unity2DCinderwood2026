using UnityEngine;

/// <summary>
/// A választható nehézségi szintek, a könnyűtől a nehézig. A mentésből ez keresi vissza a szintet, a menü ebből léptet.
/// </summary>
[CreateAssetMenu(fileName = "DifficultyCatalog", menuName = "Cinderwood/Difficulty Catalog")]
public class DifficultyCatalog : ScriptableObject
{
    [Tooltip("A szintek, a könnyűtől a nehézig.")]
    [SerializeField] private DifficultyData[] _difficulties;

    [Tooltip("Ennyiedik szint az alapértelmezett (0-tól számozva): ezt kínálja a menü, és ezt kapja a régi mentés.")]
    [SerializeField] private int _defaultIndex = 1;

    public int Count => _difficulties.Length;
    public int DefaultIndex => _defaultIndex;

    public DifficultyData Get(int index)
    {
        return _difficulties[index];
    }

    /// <summary>Megkeresi a szintet az azonosítója alapján. Ha nincs ilyen, az alapértelmezettet adja vissza.</summary>
    public DifficultyData Find(string id)
    {
        foreach (DifficultyData difficulty in _difficulties)
        {
            if (difficulty.Id == id)
            {
                return difficulty;
            }
        }

        return _difficulties[_defaultIndex];
    }
}
