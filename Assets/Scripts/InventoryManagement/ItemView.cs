using UnityEngine.UI;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler

{
    [SerializeField] private Image image;
    [SerializeField] private RectTransform rTransform;

    [SerializeField] private InventoryUI inventoryUI;

    private ItemInstance itemInstance;

    private Vector2 dragOffset;
    private Vector2 startPosition;

    private int cellSize;

    public void Initialize(ItemInstance item, int cellSize, InventoryUI ui)
    {
        itemInstance = item;
        inventoryUI = ui;
        this.cellSize = cellSize;

        var itemData = item.GetItemData();
        image.sprite = itemData.icon;
        rTransform.sizeDelta = new Vector2(
            itemData.width * cellSize,
            itemData.height * cellSize
        );

        rTransform.anchoredPosition = new Vector2(
            item.GetItemPosition().x * cellSize,
            item.GetItemPosition().y * -cellSize
        );
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        RectTransform parentRect = rTransform.parent as RectTransform;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );

        dragOffset = localPoint - rTransform.anchoredPosition;
        startPosition = rTransform.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        RectTransform parentRect = rTransform.parent as RectTransform;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint
        );

        Vector2Int cell = inventoryUI.GetCellPosition(eventData.position);

        rTransform.anchoredPosition = localPoint - dragOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Vector2Int cell;
        bool canMove;
        InventoryUI otherInventory = inventoryUI?.GetOtherInventory();

        if (inventoryUI.IsPointerOverOtherInventory(eventData.position, eventData.pressEventCamera))
        {
            cell = otherInventory.GetCellPosition(eventData.position);
            canMove = inventoryUI.TransferItem(itemInstance, cell, otherInventory);
            if (canMove)
            {
                inventoryUI.Refresh();
                otherInventory.Refresh();
            }
            else
            {
                rTransform.anchoredPosition = startPosition;
            }
        } 
        else if(inventoryUI.IsPointerOverThisInventory(eventData.position, eventData.pressEventCamera))
        {
            cell = inventoryUI.GetCellPosition(eventData.position);
            canMove = inventoryUI.MoveItem(itemInstance, cell);
            if (canMove)
            {
                startPosition = new Vector2(cell.x * cellSize, cell.y * -cellSize);
                rTransform.anchoredPosition = startPosition;
            }
            else
            {
                rTransform.anchoredPosition = startPosition;
            }
        }
        else
        {
            rTransform.anchoredPosition = startPosition;
        }
    }
}
