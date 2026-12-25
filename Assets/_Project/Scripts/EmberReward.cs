using UnityEngine;

/// <summary>
/// Töltetet ad a hősnek, amikor ez a GameObject meghal: a Health Died eseményére iratkozik fel.
/// Az ellenségekre való. A töltet nem jár minden győzelemért: az esélyét az Inspectorban lehet állítani,
/// és a nehézségi szint szorozza.
/// </summary>
[RequireComponent(typeof(Health))]
public class EmberReward : MonoBehaviour
{
    [Tooltip("Ennyi töltetet ad.")]
    [SerializeField] private int _amount = 1;

    [Tooltip("Mekkora eséllyel ad töltetet: 0 = soha, 1 = mindig (a GDD szerint 0.5).")]
    [Range(0f, 1f)]
    [SerializeField] private float _chance = 0.5f;

    private Health _health;

    private void Awake()
    {
        _health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        _health.Died += Health_Died;
    }

    private void OnDisable()
    {
        _health.Died -= Health_Died;
    }

    private void Health_Died()
    {
        // A Random.value 0 és 1 közötti véletlen szám (a 0-t és az 1-et is adhatja): 0.5-ös esélynél
        // az esetek felében nagyobb nála. A > miatt az 1-es esély valóban mindig ad.
        if (Random.value > GameSession.Difficulty.ScaleChance(_chance))
        {
            return;
        }

        // A hőst a tagje alapján keressük meg: az ellenség prefabja nem hivatkozhat a jelenet egy objektumára.
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null && player.TryGetComponent(out Embers embers))
        {
            embers.Add(_amount);
        }
    }
}
