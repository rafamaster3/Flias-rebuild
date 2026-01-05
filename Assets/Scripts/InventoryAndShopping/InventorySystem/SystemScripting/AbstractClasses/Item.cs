#if UNITY_EDITOR
using UnityEditor;
#endif

using System;
using UnityEngine;

/// <summary>
/// Inherit childs from this class to create items that 
/// can be used in the inventory system as Items Types.
/// E.g. Weapons, Potions, Materials, etc.
/// </summary>

public abstract class Item : ScriptableObject 
{
    private string itemID; // Never modify this value after creation to avoid breaking  ItemDatabase references used to Save/Load inventory
    [SerializeField] public string itemName = "Item";
    [SerializeField] public Sprite sprite;
    [SerializeField] public InventoryCategory itemCategory;
    [SerializeField] public bool stackable = true;

    [TextArea(3, 3)]
    [SerializeField] public string description = "Item function and characteristics are: ";

    public string ItemID { get => itemID;}
    // Called by the editor button
    public void RegenerateID()
    {
        itemID = Guid.NewGuid().ToString();
        Debug.Log($"[Item] Regenerated ID for {name}: {ItemID}");

#if UNITY_EDITOR
        EditorUtility.SetDirty(this); // mark asset as changed
#endif

        // Re-register in database
        ItemDatabase.AutoRegister(this);
    }

    private void OnValidate()
    {
        AutoGenerateID();
    }
    protected void AutoGenerateID()
    {
        // Auto-generate ID if missing
        if (string.IsNullOrEmpty(ItemID))
        {
            itemID = Guid.NewGuid().ToString();
            Debug.Log($"Generated new ID for {name}: {ItemID}");
        }

        // Auto-register in database
        ItemDatabase.AutoRegister(this);

    }

}