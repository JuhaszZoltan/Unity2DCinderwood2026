using UnityEngine;

/// <summary>
/// Sebzi azt, ami hozzáér: tüskére, később ellenség testére való.
/// Olyan GameObjectre tedd, amelyen trigger collider van.
/// </summary>
public class DamageOnTouch : MonoBehaviour
{
    [Tooltip("Ennyi életpontot vesz le egy érintés (a GDD szerint a tüske 2).")]
    [SerializeField] private int _damage = 2;

    // Stay, nem Enter: aki a tüskében áll, azt újra meg újra megsebzi.
    // Hogy milyen sűrűn, azt a célpont védett ideje (Health: Invulnerable Time) szabja meg.
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(_damage, transform.position);
        }
    }
}
