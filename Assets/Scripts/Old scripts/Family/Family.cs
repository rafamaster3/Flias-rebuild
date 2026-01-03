using UnityEngine;

public class Family : MonoBehaviour
{
    public FamilyData data;     //SO file that defines this family

    //public Collection familyCollection; //SO list collects all family data to keep track of family found

    private CollectibleObject collectibleObject; //To pass the FamilyData to the CollectibleObject that is used in the inventory

    private void Awake()
    {
        Debug.Log(data.collectibleName);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = data.sprite;
        collectibleObject = GetComponentInChildren<CollectibleObject>();
        collectibleObject.collectible = data;
    }
    
}
