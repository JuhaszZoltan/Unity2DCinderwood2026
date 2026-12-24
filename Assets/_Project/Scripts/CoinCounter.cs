using TMPro;
using UnityEngine;

/// <summary>
/// Érmeszámláló a HUD-on: a hős erszényének (Wallet) tartalmát írja ki.
/// A Wallet CoinsChanged eseményére frissül.
/// </summary>
public class CoinCounter : MonoBehaviour
{
    [Tooltip("A hős erszénye.")]
    [SerializeField] private Wallet _wallet;

    [Tooltip("A számot mutató szöveg.")]
    [SerializeField] private TMP_Text _label;

    private void OnEnable()
    {
        _wallet.CoinsChanged += Wallet_CoinsChanged;
    }

    private void OnDisable()
    {
        _wallet.CoinsChanged -= Wallet_CoinsChanged;
    }

    private void Start()
    {
        Refresh();
    }

    private void Wallet_CoinsChanged()
    {
        Refresh();
    }

    private void Refresh()
    {
        _label.text = _wallet.Coins.ToString();
    }
}
