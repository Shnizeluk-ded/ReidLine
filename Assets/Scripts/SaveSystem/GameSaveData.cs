using UnityEngine;

[System.Serializable]
public class GameSaveData
{
    public PlayerSaveData playerData;
    public InventorySaveData playerInventory;
    public ContainerSaveData[] containers;

    public PlayerSaveData[] players;

    public void SetPlayer(PlayerSaveData player)
    {
        if (players == null)
            players = new PlayerSaveData[0];

        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].playerId == player.playerId)
            {
                players[i] = player;
                return;
            }
        }

        System.Array.Resize(ref players, players.Length + 1);
        players[players.Length - 1] = player;
    }

    public PlayerSaveData GetPlayer(string playerId)
    {
        if (players == null) return null;

        foreach (var player in players)
        {
            if (player != null && player.playerId == playerId)
                return player;
        }

        return null;
    }
}
