using ScriptableObjects.Events;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Add this component to player object in hierarchy to collect items
/// when you collide them or press a button while in range.
/// 
/// Passes the container gameobject to the inventory manager who decides what to do.
/// 
/// Is here instead of using Inventory manager to allow inventory manager 
/// to manage inventories outside the player prefab  
/// i.e to manage inventories from different player characters or other circumstances
/// 
/// Remember: to add a Player Input Component to this same object in the inspector
/// </summary>

public class ItemCollector : MonoBehaviour
{
    [SerializeField] private Collider2D playerCollider;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private GameObject interactionSign;
    [SerializeField] private ListOfGameObjectEvent listOfCollectibleGameObjectsEvent;
    [SerializeField] private ItemEvent itemEvent;
    [SerializeField] private BoolEvent purchaseBoolEvent; // Add a general Bool Event for any Item Collector: To notify if item was or not added
    [SerializeField] private BoolListener purchaseBoolListener; // Add a general Bool Event Listener to subscribe directly from this script
    
    [SerializeField] private bool collectOnContact;

    private List<GameObject> collectiblesGameObjects = new List<GameObject>();

    private bool itemAdded = false; // Used to store the result of the purchase attempt

    /// <summary>
    /// Colelct on contact or through button sent on enable in case
    /// two different collectors switch betwen each other to change
    /// this condition depending on the game moment
    /// </summary>

    private void Start()
    {
        interactionSign.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        // Suscribe to OnInteract event of the player input
        if (playerInput)
            playerInput.actions["Interact"].performed += InteractPerformed;
    }
    private void OnDisable()
    {
        // Unsuscribe to OnInteract event of the player input
        if (playerInput)
            playerInput.actions["Interact"].performed -= InteractPerformed;

    }
    void InteractPerformed(InputAction.CallbackContext ctx)
    {
        OnInteract();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {   
        //Check for collectible items in range and add them (through event system) if collect on contact is true, else, wait for Interact action to add them
        if (collision.GetComponentInChildren<CollectibleItem>())
        {
            collectiblesGameObjects.Add(collision.gameObject); //Adds collectible to temporary list that allows to decide if items should be added on contact or wait until Interact button is pressed

            if (collectOnContact)
            {
                listOfCollectibleGameObjectsEvent.Raise(collectiblesGameObjects);                 
            }
            else
            {
                interactionSign.gameObject.SetActive(true);                
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponentInChildren<CollectibleItem>())
        {
            collectiblesGameObjects.Remove(collision.gameObject);
        }


        if (collectiblesGameObjects.Count == 0)
        {
            interactionSign.gameObject.SetActive(false);            
        }
    }

    public void OnInteract()
    {
        listOfCollectibleGameObjectsEvent.Raise(collectiblesGameObjects);        
    }

    /// <summary>
    /// Try Add an item to the inventory from a purchase event.
    /// Returns true if successful, false if not.
    /// 
    /// This tells the Shop Button if it should remove amount from the shop stock or not
    /// </summary>

    public bool AddFromPurchase(Item item)
    {
        itemAdded = false;

        //purchaseBoolEvent.AddListener(purchaseBoolListener);
        itemEvent.Raise(item);

        //itemAdded = purchaseBoolListener; // Store the result from the BoolListener
        //purchaseBoolEvent.RemoveListener(purchaseBoolListener);

        return itemAdded; // Return the result of the item addition attempt
    }    

    public void SetItemEventBool(bool value)
    {
        
        itemAdded = value;
        Debug.Log("Item added: " + itemAdded);
    }
}
