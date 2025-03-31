using UnityEngine;

/// <summary>
/// Passes an assigned collectible script object to the inventory system desired
/// </summary>

//Allows to carry Collectibles as an instance of an object since a ScriptableObject can't 
public class CollectibleObject : MonoBehaviour
{
    public Collectible collectible;

    public Collectible Collect()
    {
        //returns the collectible scriptable object
        return collectible;
    }


}
