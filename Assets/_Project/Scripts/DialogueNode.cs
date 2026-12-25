using UnityEngine;

/// <summary>
/// A párbeszéd egy csomópontja: ki beszél, mit mond, és mit válaszolhat rá a játékos.
/// Adatlap (ScriptableObject). A válaszok más csomópontokra mutatnak: a beszélgetés assetek hálója, kód nélkül szerkeszthető.
/// </summary>
[CreateAssetMenu(fileName = "NewNode", menuName = "Cinderwood/Dialogue Node")]
public class DialogueNode : ScriptableObject
{
    [Tooltip("A beszélő neve, ahogy a panel tetején megjelenik.")]
    [SerializeField] private string _speaker;

    [Tooltip("Amit a beszélő mond.")]
    [TextArea(2, 5)]
    [SerializeField] private string _text;

    [Tooltip("A játékos válaszai, a gombok sorrendjében. Legalább egy olyan kell, amelynek nincs feltétele.")]
    [SerializeField] private DialogueChoice[] _choices;

    public string Speaker => _speaker;
    public string Text => _text;
    public DialogueChoice[] Choices => _choices;
}
