using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Töltetjelző: annyi pötty világít, ahány töltet a hősnél van. A pöttyök a HUD képei (Image);
/// a script csak a színüket váltja az Embers EmbersChanged eseményére.
/// A HUD EmberPips objektumára való.
/// </summary>
public class EmberPips : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A pöttyök képei balról jobbra; annyi legyen, amennyi a töltetek maximuma.")]
    [SerializeField] private Image[] _pips;

    [Tooltip("A megszerzett töltet színe. Fehérrel a kép a saját színeiben látszik.")]
    [SerializeField] private Color _fullColor = Color.white;

    [Tooltip("Az üres hely színe: a kép sötét árnyéka marad a helyén.")]
    [SerializeField] private Color _emptyColor = new Color(0.25f, 0.25f, 0.25f, 0.8f);

    private Embers _embers;

    public void Bind(GameObject player)
    {
        _embers = player.GetComponent<Embers>();
        _embers.EmbersChanged += Embers_EmbersChanged;
        Refresh();
    }

    private void OnDestroy()
    {
        if (_embers != null)
        {
            _embers.EmbersChanged -= Embers_EmbersChanged;
        }
    }

    private void Embers_EmbersChanged()
    {
        Refresh();
    }

    private void Refresh()
    {
        for (int i = 0; i < _pips.Length; i++)
        {
            // Az első pötty akkor világít, ha legalább 1 töltet van, a második, ha legalább 2, és így tovább.
            if (i < _embers.CurrentEmbers)
            {
                _pips[i].color = _fullColor;
            }
            else
            {
                _pips[i].color = _emptyColor;
            }
        }
    }
}
