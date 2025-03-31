using UnityEngine;

public class Memory : MonoBehaviour
{
    /// <summary>
    /// Returns a random memory for the CollectibleObject
    /// to manage the collection in the memoriesInventory
    /// assigned in the inspector
    /// </summary>

    public Collection memories;
    public Inventory memoriesInventory;

    private CollectibleObject collectibleObject;

    void Start()
    {
        //Initializes CollectibleObject component
        collectibleObject = GetComponent<CollectibleObject>();

        //memories list size
        int memoriesSize = memories.collection.Count;

        //if memories not empty sets a random memory in the CollectibleObject script
        if (memories.collection.Count != 0)
        {
            collectibleObject.collectible = memories.collection[RandomCollectible(memoriesSize)];
        }
    }

    //If player collides, adds memory to memoriesInventory
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            memoriesInventory.Add(collectibleObject);
        }
    }

    //Returns random number for the memories index
    int RandomCollectible(int listSize)
    {      
        return Random.Range(0, memories.collection.Count);
    }
}
