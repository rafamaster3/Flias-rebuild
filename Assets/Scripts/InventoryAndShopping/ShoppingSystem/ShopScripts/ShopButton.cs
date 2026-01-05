using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// Add this script to a GameObject to assign to it an item 
/// that can be collected in an inventory.
/// </summary>

public class ShopButton : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
    public Item item; // Set Item in the inspector
    public int amountAvailable; 
    public int price;

    [SerializeField] private bool destroyIfEmpty = false;

    public TextMeshProUGUI amountText;
    public TextMeshProUGUI priceText;

    [SerializeField] private GameObject infoPanel;
    [SerializeField] private TextMeshProUGUI infoText; // or TMP_Text if using TextMeshPro
    [SerializeField] private bool overrideDescription;
    [TextArea] public string description;

    private List<Wallet> wallets; // List of wallets to check against
    private Wallet activeWallet; // Reference to the active player's wallet
    private ItemCollector itemCollector; // Reference to the active ItemCollector in the scene

    private void Awake()
    {
        // FInd and set UI to display description panel and text
        // Uses a parent GameObject named "ShopDisplay" to find the ItemInfoPanel this makes sure the find is alwas looking for an active object
        if (!GameObject.Find("ShopDisplay"))
        {
            Debug.LogError("ShopDisplay GameObject not found in the scene. Please ensure it is present and active and is a parent of the HopButton game object.");
            return;
        }
        else
        {
            var parent = GameObject.Find("ShopDisplay"); // must be active
            infoPanel = parent.transform.Find("ItemInfoPanel").gameObject;

            infoText = infoPanel.GetComponentInChildren<TextMeshProUGUI>();
            infoPanel.SetActive(false);
        }
    }
    private void Start()
    {
        // Assign correct wallet
        AssignCorrectWallet();

        // Initialize the amount available and price texts
        amountText.text = amountAvailable.ToString();
        priceText.text = price.ToString();                
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        PurchaseItem();
    }



    private void ShowInfo()
    {
        infoPanel.SetActive(true);
        infoText.text = overrideDescription ? description : item.description;
    }

    private void HideInfo()
    {
        infoPanel.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowInfo();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideInfo();
    }

    public void OnSelect(BaseEventData eventData)
    {
        ShowInfo();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        HideInfo();
    }
    public void OnSubmit(BaseEventData eventData)
    {
        PurchaseItem();
    }
    public void PurchaseItem()
    {
        if (FindCollector())
        {
            Debug.Log(itemCollector.name + "Collector found, proceeding with purchase.");
            if (amountAvailable > 0 && activeWallet != null )
            {
                Debug.Log($"Purchased {item.itemName} for {price} currency.");

                if (itemCollector.AddFromPurchase(item) && activeWallet.RemoveMoney(price)) // Add item to the active ItemCollector's inventory
                {
                    Debug.Log("Collector found and itemCollector.AddFromPurchase returned true.");

                    amountAvailable--;

                    amountText.text = amountAvailable.ToString();

                    if (amountAvailable <= 0 && destroyIfEmpty)
                    {
                        Destroy(gameObject);
                    }
                }
                else
                {
                    Debug.LogWarning("Inventory parameters don't accept to add this additional item or failed adding to inventory for unknown reason. Check if inventory is full or only accepts Unique items.");
                }
            }
            else
            {
                Debug.Log("Item not available for purchase or money insufficient.");
            }
        }
        else
        {
            Debug.Log("Collector not found)");
            if (amountAvailable > 0 && activeWallet != null && activeWallet.RemoveMoney(price))
            {
                Debug.Log($"Purchased {item.itemName} for {price} currency.");

                // Removr available item WITHOUT adding to any inventory
                amountAvailable--;

                amountText.text = amountAvailable.ToString();

                if (amountAvailable <= 0 && destroyIfEmpty)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    public bool FindCollector()
    {
        // Find the ItemCollector in the scene
        itemCollector = FindFirstObjectByType<ItemCollector>();
        if (itemCollector != null)
        {
            Debug.Log("ItemCollector found in the scene.");
            return true;
        }
        else
        {
            Debug.LogWarning("No ItemCollector found in the scene.");
            return false;
        }
    }

    private void AssignCorrectWallet()
    {
        WalletManager walletManager = FindFirstObjectByType<WalletManager>();
        if (walletManager != null)
        {
            wallets = walletManager.wallets;
            if (wallets.Count > 0)
            {
                foreach (Wallet wallet in wallets)
                {
                    if (wallet != null && wallet.gameObject.activeInHierarchy)
                    {
                        // Check if the wallet is active and assign it
                        activeWallet = wallet;
                        break;
                    }
                }
            }
            else
            {
                Debug.LogWarning("No wallets found in WalletManager.");
            }
        }
        else
        {
            Debug.LogError("WalletManager not found in the scene.");
        }
    }

    
}
