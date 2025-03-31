using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Adds CollectibleObjects from a specific inventory
/// </summary>

//Uses collectibleObjects instead of collectibles directly because collectibles can't be created as an instance of an object
public class Inventory : MonoBehaviour
{
    public List<Collectible> collectibles;

   public void Add (CollectibleObject collectibleObject)
    {     
               
                if (!collectibles.Contains(collectibleObject.collectible))
                {                    
                    //Add memory to the last of the list
                    collectibles.Add(collectibleObject.Collect());
                    Debug.Log("collectible added to " + this.name);

                }
            
        
        
    }

}
