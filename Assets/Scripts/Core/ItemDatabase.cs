using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif


[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public static ItemDatabase Instance
    {   get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<ItemDatabase>("ItemDatabase");

                if (_instance == null)
                    Debug.LogError("ItemDatabase asset not found in Resources folder.");
                else
                    _instance.BuildLookup();
            }

            return _instance;
    }
}
private static ItemDatabase _instance;


    public List<Item> items = new List<Item>();
    private Dictionary<string, Item> lookup;

    private void OnEnable()
    {
            
        BuildLookup();
    }

    private void BuildLookup()
    {
        lookup = new Dictionary<string, Item>();

        foreach (var item in items)
        {
            if (item == null)
            {
                items.Remove(item);
                Debug.LogWarning("[ItemDatabase] Removed missing item reference.");
            }
            ;

            if (!lookup.ContainsKey(item.ItemID))
                lookup.Add(item.ItemID, item);
        }
    }

    public static void AutoRegister(Item item)
    {
        if (Instance == null)
        {
            Debug.LogWarning("No ItemDatabase instance found in project.");
            return;
        }

        if (!Instance.items.Contains(item))
        {
            Instance.items.Add(item);
            Debug.Log($"Added {item.name} to ItemDatabase.");
        }

        Instance.BuildLookup();
    }

    public Item GetItemByID(string id)
    {
        lookup.TryGetValue(id, out var item);
        return item;

    }
#if UNITY_EDITOR
    // -----------------------------
    // BACKUP EXPORT FUNCTIONALITY
    // -----------------------------
    public void ExportBackup()
    {
        string folder = Path.Combine(Application.dataPath, "../ItemDatabaseBackups");

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        string filePath = Path.Combine(folder, $"ItemDatabaseBackup_{System.DateTime.Now:yyyy-MM-dd_HH-mm-ss}.txt");

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== ITEM DATABASE BACKUP ===");
        sb.AppendLine("Generated: " + System.DateTime.Now);
        sb.AppendLine("");
        sb.AppendLine("Backup location:");
        sb.AppendLine(folder);
        sb.AppendLine("");

        foreach (var item in items)
        {
            if (item == null) continue;

            sb.AppendLine("Item Name: " + item.name);
            sb.AppendLine("ID: " + item.ItemID);
            sb.AppendLine("");
        }

        sb.AppendLine("Total items: " + items.Count);

        File.WriteAllText(filePath, sb.ToString());

        Debug.Log($"[ItemDatabase] Backup created at:\n{filePath}");
    }
#endif
}

