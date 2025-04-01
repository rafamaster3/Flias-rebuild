using UnityEngine;

public class Memory : MonoBehaviour
{
    /// <summary>
    /// Returns a random memory for the CollectibleObject
    /// to manage the collection in the memoriesInventory
    /// assigned in the inspector
    /// </summary>

    public Collection memories;
    //public Inventory memoriesInventory, List of memory collectibles as a ScripableObject;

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


    //Returns random number for the memories index
    int RandomCollectible(int listSize)
    {      
        return Random.Range(0, memories.collection.Count);
    }
}
