using System;
using UnityEngine;

/// <summary>
/// A hős beszélgetéseinek közvetítője: a szereplő ennek szól, hogy beszélgetni szeretne, a GameFlow pedig erre iratkozik fel.
/// A szereplő a pálya jelenetében él, a párbeszéd panelje a UI jelenetben: egymásra nem hivatkozhatnak,
/// de a hőst mindketten ismerik. A hős GameObjectjére való.
/// </summary>
public class PlayerTalk : MonoBehaviour
{
    /// <summary>Akkor szól, amikor valaki beszélgetni kezd a hőssel.</summary>
    public event Action<Npc> Started;

    public void Begin(Npc npc)
    {
        OnStarted(npc);
    }

    private void OnStarted(Npc npc)
    {
        Started?.Invoke(npc);
    }
}
