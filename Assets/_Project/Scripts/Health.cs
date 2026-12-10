using System;
using UnityEngine;

/// <summary>
/// Életerő: számon tartja az életpontokat, fogadja a sebzést, és eseménnyel jelzi,
/// ha a GameObject megsérült vagy meghalt. A hősre, a ládára és az ellenségekre egyaránt való.
/// Hogy sérüléskor vagy halálkor mi történjen (villogás, visszalökés, újraindítás),
/// azt nem ez a script dönti el, hanem azok, akik feliratkoztak az eseményeire.
/// </summary>
public class Health : MonoBehaviour, IDamageable
{
    [Tooltip("A legnagyobb életerő; induláskor ennyi az aktuális is.")]
    [SerializeField] private int _maxHealth = 3;

    [Tooltip("Sebzés után ennyi másodpercig nem sebezhető újra. 0: nincs védett idő.")]
    [SerializeField] private float _invulnerableTime = 0f;

    [Tooltip("Ha be van pipálva, a GameObject megszűnik, amikor az életerő elfogy (láda, ellenség). A hősnél nincs bepipálva.")]
    [SerializeField] private bool _destroyOnDeath = true;

    private int _currentHealth;

    // A játék órája (Time.time) szerinti időpont, ameddig a védett idő tart.
    private float _invulnerableUntil;

    /// <summary>Nem halálos sebzés után szól. A paramétere a sebzés forrásának helye.</summary>
    public event Action<Vector2> Damaged;

    /// <summary>Akkor szól, amikor az életerő elfogyott.</summary>
    public event Action Died;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _currentHealth <= 0;
    public bool IsInvulnerable => Time.time < _invulnerableUntil;

    private void Awake()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int amount, Vector2 sourcePosition)
    {
        // Halottat nem sebzünk tovább, és a védett idő alatt sem ér semmit a találat.
        if (IsDead || IsInvulnerable)
        {
            return;
        }

        _currentHealth = Mathf.Max(_currentHealth - amount, 0);

        if (IsDead)
        {
            Die();
            return;
        }

        _invulnerableUntil = Time.time + _invulnerableTime;
        OnDamaged(sourcePosition);
    }

    /// <summary>
    /// Azonnali halál, a védett időtől függetlenül (például a pálya alatti KillZone hívja).
    /// </summary>
    public void Kill()
    {
        if (IsDead)
        {
            return;
        }

        _currentHealth = 0;
        Die();
    }

    private void Die()
    {
        OnDied();

        if (_destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }

    // Az eseményt kiváltó metódusok. A ?. miatt akkor sincs hiba, ha senki nem iratkozott fel.
    private void OnDamaged(Vector2 sourcePosition)
    {
        Damaged?.Invoke(sourcePosition);
    }

    private void OnDied()
    {
        Died?.Invoke();
    }
}
