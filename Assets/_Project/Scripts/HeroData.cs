using UnityEngine;

/// <summary>
/// Egy választható hős adatlapja: név, leírás, arckép, és a prefab, amely a pályára kerül.
/// A számai (élet, mana, sebesség) nem itt vannak, hanem a prefab componentjein: ott látszanak, ahol használjuk őket.
/// </summary>
[CreateAssetMenu(fileName = "NewHero", menuName = "Cinderwood/Hero")]
public class HeroData : ScriptableObject
{
    [Tooltip("Állandó azonosító: a mentett játék ezzel hivatkozik a hősre. Soha ne írd át.")]
    [SerializeField] private string _id;

    [Tooltip("A hős neve, ahogy a játékos látja.")]
    [SerializeField] private string _displayName;

    [Tooltip("Egy-két mondat: miben más, mint a többi.")]
    [TextArea(2, 4)]
    [SerializeField] private string _description;

    [Tooltip("A választópanelen látszó kép.")]
    [SerializeField] private Sprite _portrait;

    [Tooltip("Ez kerül a pályára. Player címkéje legyen.")]
    [SerializeField] private GameObject _prefab;

    public string Id => _id;
    public string DisplayName => _displayName;
    public string Description => _description;
    public Sprite Portrait => _portrait;
    public GameObject Prefab => _prefab;
}
