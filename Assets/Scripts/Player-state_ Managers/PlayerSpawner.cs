using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    public int numberOfPlayers = 1;
    public bool keepLastPositionsOnReload = true;
    public Vector3[] spawnPositions;

    private void Start()
    {
        // If players already exist (scene reload), reposition them
        if (PlayerManager.Instance.players.Count > 0)
        {
            for (int i = 0; i < PlayerManager.Instance.players.Count; i++)
            {
                if (keepLastPositionsOnReload)
                {
                    PlayerManager.Instance.players[i].transform.position = PlayerManager.Instance.players[i].PlayerData.Position; 
                    PlayerManager.Instance.players[i].transform.rotation = PlayerManager.Instance.players[i].PlayerData.Rotation; 
                }
                else
                {
                    PlayerManager.Instance.players[i].transform.position = spawnPositions[i];
                    PlayerManager.Instance.players[i].transform.rotation = Quaternion.identity;
                }
            }
            return;
        }

        // Otherwise, spawn new players
        for (int i = 0; i < numberOfPlayers; i++)
        {
            Instantiate(
                playerPrefab,
                spawnPositions[i],
                Quaternion.identity
            );

        }
    }
}