using UnityEngine;
using TMPro;

/// <summary>
/// Tracks the amount of money a player has in their wallet.
/// </summary>

public class MoneyDisplay : MonoBehaviour
{
    [SerializeField] private IntVariable money;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private IntVariable coins;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private IntVariable mana;
    [SerializeField] private TextMeshProUGUI manaText;


    private void Update()
    {
        moneyText.text = "Money available: " + money.Value.ToString();
        coinsText.text = "Coins available: " + coins.Value.ToString();
        manaText.text = "Mana available: " + mana.Value.ToString();

    }
}
