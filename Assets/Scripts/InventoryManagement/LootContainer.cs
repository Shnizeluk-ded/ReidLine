using UnityEngine;

public class LootContainer : MonoBehaviour
{
    [SerializeField] private Inventory inventory;

    public Inventory GetInventory()
    {
        return inventory;
    }
}