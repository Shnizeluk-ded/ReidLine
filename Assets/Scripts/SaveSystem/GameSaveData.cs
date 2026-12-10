using UnityEngine;

[System.Serializable]
public class GameSaveData
{
    public PlayerSaveData playerData;
    public InventorySaveData playerInventory;
    public ContainerSaveData[] containers;
}
