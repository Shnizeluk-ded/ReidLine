using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int inventoryWidth;
    [SerializeField] private int inventoryHeight;

    [SerializeField] private List<ItemInstance> items = new List<ItemInstance>();

    public List<ItemInstance> GetItems()
    {
        return items;
    }

    public bool CanPlaceItem(ItemInstance item, Vector2Int position)
    {
        if (position.x < 0 || position.y < 0)
        {
            return false;
        }

        var itemData = item.GetItemData();

        if (!((itemData.width + position.x <= inventoryWidth) && (itemData.height + position.y <= inventoryHeight)))
        {
            return false;
        }

        foreach (var i in items)
        {

            if (item.GetId() == i.GetId())
                continue;
            if(!(itemData.width + position.x <= i.GetItemPosition().x
                || position.x >= i.GetItemPosition().x + i.GetItemData().width
                || position.y >= i.GetItemPosition().y + i.GetItemData().height
                || itemData.height + position.y <= i.GetItemPosition().y))
            {

                return false;
            }
                
        }
        return true;
    }

    public bool AddItem(ItemInstance item, Vector2Int position)
    {
        if (items.Exists(i => i.GetId() == item.GetId()))
            return false;

        if (CanPlaceItem(item, position))
        {
            items.Add(item);
            item.SetItemPosition(position);
            return true;
        }
        return false;
    }
    public bool RemoveItem(ItemInstance item)
    {
        return items.Remove(item);
    }
    public bool TransferItem(ItemInstance item, Vector2Int position, Inventory targetInventory)
    {
        if(!items.Contains(item)) return false;
        if(targetInventory == this) return false;

        if (!targetInventory.AddItem(item, position))
            return false;

        RemoveItem(item);
        return true;
    }

    public bool MoveItem(ItemInstance item, Vector2Int newPosition)
    {
        if (!items.Contains(item))
            return false;

        if (!CanPlaceItem(item, newPosition))
            return false;

        item.SetItemPosition(newPosition);
        return true;
    }

    //public InventorySaveData GetSaveData()
    //{
    //    var data = new InventorySaveData();
    //    data.items = new ItemSaveData[items.Count];
    //    for (int i = 0; i < items.Count; i++)
    //    {
    //        var itemSaveData = new ItemSaveData();
    //        itemSaveData.itemId = 
    //    }
    //}
}
