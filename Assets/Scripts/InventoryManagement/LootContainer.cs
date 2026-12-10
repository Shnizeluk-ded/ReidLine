using UnityEngine;

public class LootContainer : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private string containerId;

    public Inventory GetInventory()
    {
        return inventory;
    }

    public string GetContainerId()
    {
        return containerId;
    }

    public void LoadFromSave(ContainerSaveData saveData, ItemDatabase database)
    {
        if (saveData == null) return;

        inventory.LoadFromSave(saveData.inventoryData, database);
    }

    public ContainerSaveData GetSaveData()
    {
        return new ContainerSaveData
        {
            containerId = containerId,
            inventoryData = inventory.GetSaveData()
        };
    }
}