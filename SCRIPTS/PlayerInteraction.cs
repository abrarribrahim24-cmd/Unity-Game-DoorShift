using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 18f;

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        if (playerCamera == null)
        {
            Debug.LogError("PlayerInteraction: Player Camera is NOT assigned!");
            return;
        }

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Ray ray =
            playerCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance))
        {
            Debug.Log(
                "CLICK HIT: " +
                hit.collider.gameObject.name
            );

            DoorInteraction door =
                hit.collider.GetComponentInParent<DoorInteraction>();

            if (door != null)
            {
                Debug.Log(
                    "DOOR FOUND: " +
                    door.gameObject.name
                );

                door.Interact();
            }
            else
            {
                Debug.Log(
                    "CLICKED OBJECT HAS NO DOOR INTERACTION."
                );
            }
        }
        else
        {
            Debug.Log("CLICK HIT NOTHING.");
        }
    }
}