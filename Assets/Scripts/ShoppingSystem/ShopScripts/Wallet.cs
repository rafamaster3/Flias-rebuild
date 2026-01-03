using UnityEngine;

/// <summary>
/// Tracks the amount of money a player has in their wallet.
/// </summary>

public class Wallet : MonoBehaviour
{
    public IntVariable money;
        
    public void AddMoney(int amount)
    {
        money.Value += amount;
    }

    public bool RemoveMoney(int amount)
    {
        if (money.Value >= amount)
        {
            money.Value -= amount;
            return true;
        }
        else
        {
            Debug.LogWarning("Not enough money to remove the specified amount.");
            return false;
        }
    }
    
}
