using UnityEngine;

[CreateAssetMenu(menuName = "Items/ItemData")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemId;

    public string itemName;
    public Sprite icon;
    public int width;
    public int height;

    public string GetItemId()
    {
        return itemId;
    }
}
