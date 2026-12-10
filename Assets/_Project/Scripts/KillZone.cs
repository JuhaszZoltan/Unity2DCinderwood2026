using UnityEngine;

/// <summary>
/// A pálya alatti "takarító" trigger: aminek életereje van, és beleesik, az azonnal meghal.
/// Hogy a halál után mi történik (a hősnél: újraindul a pálya), azt a halott saját scriptjei döntik el.
/// Olyan GameObjectre való, amelyen trigger collider van.
/// </summary>
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Health health))
        {
            health.Kill();
        }
    }
}
