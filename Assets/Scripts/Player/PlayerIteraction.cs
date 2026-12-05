using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private InputActionReference interactAction;

    [SerializeField] private InventoryWindowController windowController;


    private void OnEnable()
    {
        interactAction.action.performed += OnInteract;
        interactAction.action.Enable();
    }

    private void OnDisable()
    {
        interactAction.action.performed -= OnInteract;
        interactAction.action.Disable();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (windowController.IsInventoryOpen)
        {
            windowController.ClosePlayerInventory();
            return;
        }

        if (Physics.Raycast(
            playerCamera.position,
            playerCamera.forward,
            out RaycastHit hit,
            interactDistance))
        {
            LootContainer container = hit.collider.GetComponentInParent<LootContainer>();

            if (container != null)
            {
                windowController.OpenContainer(container.GetInventory());
            }
        }
    }
}