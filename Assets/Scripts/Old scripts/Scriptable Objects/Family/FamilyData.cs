using UnityEngine;

[CreateAssetMenu(fileName = "FamilyData", menuName = "Scriptable Objects/FamilyData")]
public class FamilyData : Item
{
    public Sprite photo;    
    public Animation animation;
    [SerializeField] TextAsset dialogue;

    public TextAsset Dialogue { get => dialogue; }

    private void OnValidate()
    {
        stackable = false;
        itemCategory = InventoryCategory.Family;
        AutoGenerateID();
    }
    
}
