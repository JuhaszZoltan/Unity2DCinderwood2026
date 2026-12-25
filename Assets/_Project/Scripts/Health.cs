using System;
using UnityEngine;

/// <summary>
/// Életerő: számon tartja az életpontokat, fogadja a sebzést, és eseménnyel jelzi,
/// ha az életerő megváltozott, illetve ha a GameObject megsérült vagy meghalt. A hősre, a ládára és az ellenségekre egyaránt való.
/// Hogy sérüléskor vagy halálkor mi történjen (villogás, visszalökés, újraindítás),
/// azt nem ez a script dönti el, hanem azok, akik feliratkoztak az eseményeire.
/// Az életcsík is ilyen feliratkozó: a HealthChanged eseményre rajzolja újra magát.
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

    /// <summary>Minden változás után szól, a halálos találat után is. Az új értéket a CurrentHealth adja.</summary>
    public event Action HealthChanged;

    /// <summary>Nem halálos sebzés után szól. A paramétere a sebzés forrásának helye.</summary>
    public event Action<Vector2> Damaged;

    /// <summary>Akkor szól, amikor az életerő elfogyott.</summary>
    public event Action Died;

    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _maxHealth;
    public bool IsDead => _currentHealth <= 0;
    public bool IsInvulnerable => Time.time < _invulnerableUntil;

    /// <summary>Ennyi másodpercig védett egy sérülés után.</summary>
    public float InvulnerableTime => _invulnerableTime;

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
        OnHealthChanged();

        if (IsDead)
        {
            Die();
            return;
        }

        Protect(_invulnerableTime);
        OnDamaged(sourcePosition);
    }

    /// <summary>
    /// Megpróbál visszaadni ennyi életpontot (a maximum fölé nem megy). Ha az életerő teli van,
    /// vagy a GameObject már halott, semmi nem változik, és hamisat ad vissza.
    /// </summary>
    public bool TryHeal(int amount)
    {
        if (IsDead || _currentHealth >= _maxHealth)
        {
            return false;
        }

        _currentHealth = Mathf.Min(_currentHealth + amount, _maxHealth);
        OnHealthChanged();
        return true;
    }

    /// <summary>
    /// Megszorozza a legnagyobb életerőt, és teletölti (nehézségi szint). A pálya elején kell hívni, az első sebzés előtt.
    /// </summary>
    public void ScaleMaxHealth(float scale)
    {
        // Egész életpontok vannak: kerekítünk, és nagyon kicsi szorzónál is marad legalább egy.
        _maxHealth = Mathf.Max(Mathf.RoundToInt(_maxHealth * scale), 1);
        _currentHealth = _maxHealth;
        OnHealthChanged();
    }

    /// <summary>
    /// Ennyi másodpercig nem sebezhető (például vetődés közben). A már futó, hosszabb védettséget nem rövidíti le.
    /// </summary>
    public void Protect(float duration)
    {
        _invulnerableUntil = Mathf.Max(_invulnerableUntil, Time.time + duration);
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
        OnHealthChanged();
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
    private void OnHealthChanged()
    {
        HealthChanged?.Invoke();
    }

    private void OnDamaged(Vector2 sourcePosition)
    {
        Damaged?.Invoke(sourcePosition);
    }

    private void OnDied()
    {
        Died?.Invoke();
    }
}
