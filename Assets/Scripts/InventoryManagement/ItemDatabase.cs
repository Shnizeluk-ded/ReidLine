using UnityEngine;

[CreateAssetMenu(menuName = "Items/ItemDatabase")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField] private ItemData[] itemDatas;

    public ItemData GetItemData(string itemId)
    {
        foreach (var item in itemDatas) 
        { 
            if(item.GetItemId() == itemId)
                return item;
        }
        return null;
    }
}
