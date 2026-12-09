using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryWindowController : MonoBehaviour
{
    [SerializeField] private GameObject playerInventoryPanel;
    [SerializeField] private GameObject containerInventoryPanel;

    [SerializeField] private InputActionReference openInventoryAction;
    [SerializeField] private InputActionReference closeInventoryAction;

    [SerializeField] private Player player;

    [SerializeField] private InventoryUI playerInventoryUI;
    [SerializeField] private InventoryUI containerInventoryUI;

    private bool isInventoryOpen;

    public bool IsInventoryOpen => isInventoryOpen;

    public void OpenPlayerInventory()
    {
        playerInventoryPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        player.SetInputEnabled(false);

        isInventoryOpen = true;
    }

    public void ClosePlayerInventory()
    {
        playerInventoryPanel.SetActive(false);
        containerInventoryPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        player.SetInputEnabled(true);

        isInventoryOpen = false;
        Debug.Log($"Inventory closed. Cursor: {Cursor.lockState}, Visible: {Cursor.visible}");
    }

    private void OnEnable()
    {
        openInventoryAction.action.performed += OnInventoryKeyPressed;
        openInventoryAction.action.Enable();

        closeInventoryAction.action.performed += OnCloseInventory;
        closeInventoryAction.action.Enable();
    }

    private void OnDisable()
    {
        openInventoryAction.action.performed -= OnInventoryKeyPressed;
        openInventoryAction.action.Disable();

        closeInventoryAction.action.performed -= OnCloseInventory;
        closeInventoryAction.action.Disable();
    }

    private void OnInventoryKeyPressed(InputAction.CallbackContext context)
    {
        if (playerInventoryPanel.activeSelf)
            ClosePlayerInventory();
        else
            OpenPlayerInventory();
    }

    public void OpenContainer(Inventory containerInventory)
    {
        containerInventoryUI.SetInventory(containerInventory);

        playerInventoryPanel.SetActive(true);
        containerInventoryPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        player.SetInputEnabled(false);

        isInventoryOpen = true;
    }

    private void OnCloseInventory(InputAction.CallbackContext context)
    {
        if (isInventoryOpen)
            ClosePlayerInventory();
    }
}
