using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A párbeszéd egy válaszgombja. A DialogueUI hozza létre a ChoiceButton prefabból, és megmondja neki,
/// hányadik válasz az övé; kattintáskor a gomb ezt a sorszámot adja vissza. A prefab gyökerére való.
/// </summary>
public class DialogueChoiceButton : MonoBehaviour
{
    [Tooltip("A gomb Button componente (ugyanezen az objektumon).")]
    [SerializeField] private Button _button;

    [Tooltip("A gomb felirata (a gyerekobjektum szövege).")]
    [SerializeField] private TMP_Text _label;

    private DialogueUI _owner;
    private int _index;

    public void Setup(DialogueUI owner, int index, string label)
    {
        _owner = owner;
        _index = index;
        _label.text = label;
    }

    /// <summary>A kijelölést erre a gombra teszi (billentyűzethez és kontrollerhez).</summary>
    public void Select()
    {
        _button.Select();
    }

    /// <summary>A prefabban a gomb On Click () eseménye hívja.</summary>
    public void Click()
    {
        _owner.Choose(_index);
    }
}
