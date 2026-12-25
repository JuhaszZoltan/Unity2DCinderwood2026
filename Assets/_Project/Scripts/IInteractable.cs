using UnityEngine;

/// <summary>
/// Olyan dolog a pályán, amellyel a hős az Interact gombbal csinálhat valamit (kapu, később láda vagy árus).
/// Ugyanaz az ötlet, mint az IDamageable: aki megnyomja a gombot, annak nem kell tudnia, mi áll előtte.
/// </summary>
public interface IInteractable
{
    /// <summary>A hős megnyomta előtte az Interact gombot. A paraméter az, aki megnyomta.</summary>
    void Interact(GameObject actor);

    /// <summary>Mit tehet itt a hős? A gombjelzés írja ki. Ha most nincs mit tenni, üres szöveg.</summary>
    string GetPrompt(GameObject actor);
}
