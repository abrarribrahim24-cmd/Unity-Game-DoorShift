using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHeadBob : MonoBehaviour
{
    [Header("Head Bob Settings")]
    [SerializeField] private float bobFrequency = 5f;
    [SerializeField] private float bobAmount = 0.015f;
    [SerializeField] private float sideAmount = 0.008f;

    private Vector3 initialPosition;
    private float bobTimer;

    private void Start()
    {
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        bool isMoving =
            Keyboard.current.wKey.isPressed ||
            Keyboard.current.sKey.isPressed ||
            Keyboard.current.aKey.isPressed ||
            Keyboard.current.dKey.isPressed;

        HandleHeadBob(isMoving);
    }

    private void HandleHeadBob(bool isMoving)
    {
        if (isMoving)
        {
            bobTimer += Time.deltaTime * bobFrequency;

            float verticalBob =
                Mathf.Sin(bobTimer) * bobAmount;

            float horizontalBob =
                Mathf.Cos(bobTimer * 0.5f) * sideAmount;

            transform.localPosition =
                initialPosition +
                new Vector3(
                    horizontalBob,
                    verticalBob,
                    0f
                );
        }
        else
        {
            bobTimer = 0f;

            transform.localPosition =
                Vector3.Lerp(
                    transform.localPosition,
                    initialPosition,
                    Time.deltaTime * 8f
                );
        }
    }
}