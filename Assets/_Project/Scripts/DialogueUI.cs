using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// A párbeszéd panelje: kiírja a csomópont szövegét, gombot készít minden most választható válaszból,
/// és végrehajtja, amit a játékos választott. Hogy közben áll-e a játék, azt nem ő dönti el: az a GameFlow dolga.
/// A HUD DialoguePanel objektumára való.
/// </summary>
public class DialogueUI : MonoBehaviour
{
    [Tooltip("A beszélő neve.")]
    [SerializeField] private TMP_Text _speakerLabel;

    [Tooltip("Amit a beszélő mond.")]
    [SerializeField] private TMP_Text _textLabel;

    [Tooltip("Ez alá kerülnek a válaszgombok (Vertical Layout Group van rajta).")]
    [SerializeField] private Transform _choiceParent;

    [Tooltip("Ebből a prefabból készül minden válaszgomb.")]
    [SerializeField] private DialogueChoiceButton _choiceButtonPrefab;

    [Tooltip("A felület hangjait megszólaltató AudioSource (a HUD vásznon van).")]
    [SerializeField] private AudioSource _uiSource;

    [Tooltip("Továbblépéskor szól.")]
    [SerializeField] private AudioClip _clickSound;

    // Az éppen látható válaszok, a gombok sorrendjében. A csomópont választ is tartalmazhat, amely most nem választható.
    private readonly List<DialogueChoice> _visibleChoices = new List<DialogueChoice>();

    private Npc _npc;
    private Inventory _inventory;

    /// <summary>Akkor szól, amikor a beszélgetés véget ért.</summary>
    public event Action Finished;

    /// <summary>Elindítja a beszélgetést. Az actor a hős: az ő táskája dönti el, mit mondhat.</summary>
    public void Show(Npc npc, GameObject actor)
    {
        _npc = npc;
        _inventory = actor.GetComponent<Inventory>();
        ShowNode(npc.StartNode);
    }

    /// <summary>A válaszgombok hívják.</summary>
    public void Choose(int index)
    {
        DialogueChoice choice = _visibleChoices[index];

        if (choice.HandsOver)
        {
            _npc.Receive(choice.RequiredItem, _inventory);
        }

        if (choice.Next == null)
        {
            OnFinished();
            return;
        }

        PlaySound(_clickSound);
        ShowNode(choice.Next);
    }

    private void ShowNode(DialogueNode node)
    {
        _speakerLabel.text = node.Speaker;
        _textLabel.text = node.Text;
        _visibleChoices.Clear();

        // Az előző csomópont gombjai mennek, az újéi jönnek.
        foreach (Transform child in _choiceParent)
        {
            Destroy(child.gameObject);
        }

        foreach (DialogueChoice choice in node.Choices)
        {
            if (choice.IsAvailable(_inventory))
            {
                AddButton(choice);
            }
        }
    }

    private void AddButton(DialogueChoice choice)
    {
        DialogueChoiceButton button = Instantiate(_choiceButtonPrefab, _choiceParent);

        // A sorszám a látható válaszok között értendő, nem a csomópont tömbjében.
        button.Setup(this, _visibleChoices.Count, choice.Label);
        _visibleChoices.Add(choice);

        if (_visibleChoices.Count == 1)
        {
            button.Select();
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (_uiSource != null && clip != null)
        {
            _uiSource.PlayOneShot(clip);
        }
    }

    private void OnFinished()
    {
        Finished?.Invoke();
    }
}
