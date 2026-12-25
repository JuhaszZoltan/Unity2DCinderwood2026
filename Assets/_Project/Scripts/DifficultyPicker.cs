using TMPro;
using UnityEngine;

/// <summary>
/// A nehézség választója: egy gomb, amely minden megnyomásra a következő szintre lép, az utolsó után az elsőre.
/// Kiírja a szint nevét és leírását. A hősválasztó panel DifficultyPicker objektumára való.
/// </summary>
public class DifficultyPicker : MonoBehaviour
{
    [Tooltip("A választható szintek.")]
    [SerializeField] private DifficultyCatalog _catalog;

    [Tooltip("A gomb felirata.")]
    [SerializeField] private TMP_Text _nameText;

    [Tooltip("A szint leírása a gomb alatt.")]
    [SerializeField] private TMP_Text _descriptionText;

    private int _index;

    /// <summary>Az éppen választott szint.</summary>
    public DifficultyData Current => _catalog.Get(_index);

    /// <summary>A hősválasztó hívja, amikor megnyílik: minden új játék az alapértelmezett szintről indul.</summary>
    public void ResetToDefault()
    {
        _index = _catalog.DefaultIndex;
        Refresh();
    }

    /// <summary>A gomb hívja.</summary>
    public void Next()
    {
        _index = (_index + 1) % _catalog.Count;
        Refresh();
    }

    private void Refresh()
    {
        _nameText.text = $"Difficulty: {Current.DisplayName}";
        _descriptionText.text = Current.Description;
    }
}
