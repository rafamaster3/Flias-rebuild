using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerState : MonoBehaviour
{
    PlayerSaveData playerData = new PlayerSaveData();

    public PlayerSaveData PlayerData { get => playerData; set => playerData = value; }

    private void Start()
    {
        // Register this player in the manager
        PlayerManager.Instance.RegisterPlayer(this);

        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        // Unregister when destroyed
        if (PlayerManager.Instance != null)
            PlayerManager.Instance.UnregisterPlayer(this);
    }
}