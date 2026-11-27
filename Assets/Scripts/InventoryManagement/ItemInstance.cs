using UnityEngine;

[System.Serializable]
public class ItemInstance
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private Vector2Int position;
    [SerializeField] private int id;

    public ItemData GetItemData()
    {
        return itemData;
    }

    public Vector2Int GetItemPosition()
    {
        return position;
    }

    public int GetId()
    {
        return id;
    }

    public void SetItemPosition(Vector2Int newPosition)
    {
        position = newPosition;
    }
}
