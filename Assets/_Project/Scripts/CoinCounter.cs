using TMPro;
using UnityEngine;

/// <summary>
/// Érmeszámláló a HUD-on: a hős erszényének (Wallet) tartalmát írja ki.
/// A Wallet CoinsChanged eseményére frissül.
/// </summary>
public class CoinCounter : MonoBehaviour, IPlayerBindable
{
    [Tooltip("A számot mutató szöveg.")]
    [SerializeField] private TMP_Text _label;

    private Wallet _wallet;

    public void Bind(GameObject player)
    {
        _wallet = player.GetComponent<Wallet>();
        _wallet.CoinsChanged += Wallet_CoinsChanged;
        Refresh();
    }

    private void OnDestroy()
    {
        if (_wallet != null)
        {
            _wallet.CoinsChanged -= Wallet_CoinsChanged;
        }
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
