using UnityEngine;

/// <summary>
/// A választható hősök listája. A mentésből ez keresi vissza az adatlapot, ahogy a tárgyaknál az ItemCatalog.
/// </summary>
[CreateAssetMenu(fileName = "HeroCatalog", menuName = "Cinderwood/Hero Catalog")]
public class HeroCatalog : ScriptableObject
{
    [Tooltip("A választható hősök. Az első az alapértelmezett: ő jön, ha a mentésben nincs hős.")]
    [SerializeField] private HeroData[] _heroes;

    /// <summary>Megkeresi a hőst az azonosítója alapján. Ha nincs ilyen, az elsőt adja vissza.</summary>
    public HeroData Find(string id)
    {
        foreach (HeroData hero in _heroes)
        {
            if (hero.Id == id)
            {
                return hero;
            }
        }

        return _heroes[0];
    }
}
