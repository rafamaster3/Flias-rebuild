using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class SaveData
{
    public List<PlayerSaveData> players = new();
}

[Serializable]
public class PlayerSaveData
{
    private int money;
    private int itemsCollected;
    private int familyFound;
    private List<string> inventoryItems = new();
    private Vector3 position;
    private Quaternion rotation;
    private string currentScene;

    public int Money { get => money; set => money = value; }

    public int ItemsCollected
    {
        get => itemsCollected;
        set => itemsCollected = value;
    }

    public int FamilyFound
    {
        get => familyFound;
        set => familyFound = value;
    }

    public List<string> InventoryItems
    {
        get => inventoryItems;
        set => inventoryItems = value;
    }

    public Vector3 Position
    {
        get => position;
        set => position = value;
    }

    public Quaternion Rotation
    {
        get => rotation;
        set => rotation = value;
    }

    public string CurrentScene
    {
        get => currentScene;
        set => currentScene = value;
    }
}

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance;

    private string savePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SaveGame()
    {
        SaveData save = new SaveData();

        foreach (var player in PlayerManager.Instance.players)
        {
            PlayerSaveData p = player.PlayerData;

            save.players.Add(p);
        }

        string json = JsonUtility.ToJson(save, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Game saved to: " + savePath);
    }

    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("No save file found.");
            return;
        }

        string json = File.ReadAllText(savePath);
        SaveData save = JsonUtility.FromJson<SaveData>(json);

        for (int i = 0; i < save.players.Count; i++)
        {
            if (i >= PlayerManager.Instance.players.Count)
            {
                Debug.LogWarning("Save has more players than current session.");
                break;
            }

            var player = PlayerManager.Instance.players[i];
            var data = save.players[i];

            player.PlayerData = data;
        }

        Debug.Log("Game loaded.");
    }
}