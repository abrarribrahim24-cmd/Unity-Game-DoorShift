using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Look Settings")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float maxVerticalAngle = 75f;

    private float horizontalRotation;
    private float verticalRotation;

    private void Start()
    {
        horizontalRotation = 0f;
        verticalRotation = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        LookAround();
    }

    private void LookAround()
    {
        if (Mouse.current == null)
            return;

        Vector2 mouseInput = Mouse.current.delta.ReadValue();

        float mouseX = mouseInput.x * mouseSensitivity;
        float mouseY = mouseInput.y * mouseSensitivity;

        horizontalRotation += mouseX;
        verticalRotation -= mouseY;

        // Horizontal rotation is now unlimited.
        // This gives the player full 360° looking.
        verticalRotation = Mathf.Clamp(
            verticalRotation,
            -maxVerticalAngle,
            maxVerticalAngle
        );

        transform.localRotation = Quaternion.Euler(
            0f,
            horizontalRotation,
            0f
        );

        cameraTransform.localRotation = Quaternion.Euler(
            verticalRotation,
            0f,
            0f
        );
    }
}