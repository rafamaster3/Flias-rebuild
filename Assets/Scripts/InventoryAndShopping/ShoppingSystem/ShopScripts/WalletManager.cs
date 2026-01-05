using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Assign the specific wallet a shop relates to.
/// </summary>

public class WalletManager : MonoBehaviour
{
    public List<Wallet> wallets = new List<Wallet>();

    private void Start()
    {
        foreach (var wallet in wallets)
        {
            if (wallet == null)
            {
                Debug.LogError("One of the wallets in the WalletManager is not assigned. Please assign all wallets in the inspector.");
            }
        }
        if (wallets == null || wallets.Count == 0)
        {
            Debug.LogError("No wallets assigned to the WalletManager. Please assign at least one wallet in the inspector.");
        }
    }
}
