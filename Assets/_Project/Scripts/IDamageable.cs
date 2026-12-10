using UnityEngine;

/// <summary>
/// Minden, ami sebezhető: a hős, a láda, később az ellenségek.
/// Aki sebez (tűzgolyó, tüske), annak elég ennyit tudnia a célpontjáról.
/// </summary>
public interface IDamageable
{
    /// <summary>
    /// Sebzést okoz a célpontnak.
    /// </summary>
    /// <param name="amount">A sebzés mértéke életpontban.</param>
    /// <param name="sourcePosition">Honnan érkezett a sebzés (világkoordináta); a visszalökés irányához kell.</param>
    void TakeDamage(int amount, Vector2 sourcePosition);
}
