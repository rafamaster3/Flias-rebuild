using ScriptableObjects.Events;
using UnityEngine;

public class Family : InteractionScript
{
    [SerializeField] private FamilyData data;     //SO file that defines this family
    [SerializeField] private ItemEvent tryAddItemEvent;     // Event to try to add family to inventory, can be listened by faily album inventory and General Manager
    [SerializeField] private DialogueManager dialogueManager;     // Event to try to add family to inventory, can be listened by faily album inventory and General Manager


    //public Inventory familyInventory; //SO list collects all family data to keep track of family found


    private void Awake()
    {
        Debug.Log(data.itemName);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = data.sprite;        
    }
    public  override void Interact()
    { 
        Debug.Log("Interacting with family: " + data.itemName);
        tryAddItemEvent.Raise(data); // Try to add family data to inventory
        dialogueManager.LoadFamilyData(data); // Load family data into dialogue manager
        dialogueManager.ContinueStory();
    }

    public override void Disable()
    {
        dialogueManager.CloseDialogue();
    }
    
}
