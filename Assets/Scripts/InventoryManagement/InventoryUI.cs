using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform containerTransform;
    [SerializeField] private ItemView itemViewPrefab;

    [SerializeField] private InventoryUI otherInventoryUI;

    [SerializeField] private RectTransform gridRect;

    private int cellSize = 64;

    private void Start()
    {
        Refresh();
    }

    public bool CanPlaceItem(ItemInstance item, Vector2Int position)
    {
        return inventory.CanPlaceItem(item, position);
    }

    public bool MoveItem(ItemInstance item, Vector2Int newPosition)
    {
        return inventory.MoveItem(item, newPosition);
    }

    public bool TransferItem(ItemInstance item, Vector2Int position, InventoryUI targetUI)
    {
        return inventory.TransferItem(item, position, targetUI.inventory);
    }

    public void Refresh()
    {
        for (int i = containerTransform.childCount - 1; i >= 0; i--)
        {
            Destroy(containerTransform.GetChild(i).gameObject);
        }

        var items = inventory.GetItems();

        foreach (var item in items)
        {
            var itemView = Instantiate(itemViewPrefab, containerTransform);
            itemView.Initialize(item, cellSize, this);
        }
    }

    public Vector2Int GetCellPosition(Vector2 screenPosition)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            gridRect,
            screenPosition,
            null,
            out Vector2 localPoint
        );

        int x = Mathf.FloorToInt(localPoint.x / cellSize);
        int y = Mathf.FloorToInt(-localPoint.y / cellSize);

        return new Vector2Int(x, y);
    }

    public bool IsPointerOverOtherInventory(Vector2 screenPosition, Camera eventCamera)
    {
        if (otherInventoryUI == null)
            return false;

        return RectTransformUtility.RectangleContainsScreenPoint(otherInventoryUI.gridRect, screenPosition, eventCamera);
    }
    public bool IsPointerOverThisInventory(Vector2 screenPosition, Camera eventCamera)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(gridRect, screenPosition, eventCamera);
    }

    public InventoryUI GetOtherInventory()
    {
        return otherInventoryUI;
    }

    public void SetInventory(Inventory newInventory)
    {
        inventory = newInventory;
        Refresh();
    }

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Vector2Int cell = GetCellPosition(mousePosition);

            Debug.Log(cell);
        }
    }
}

