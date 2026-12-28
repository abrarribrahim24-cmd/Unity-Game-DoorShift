using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Footsteps")]
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private float footstepInterval = 0.45f;

    private float footstepTimer;
    private bool wasMoving;

    private void Start()
    {
        if (footstepAudio == null)
        {
            footstepAudio = GetComponent<AudioSource>();
        }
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

        HandleFootsteps(isMoving);
    }

    private void HandleFootsteps(bool isMoving)
    {
        if (!isMoving)
        {
            footstepTimer = 0f;
            wasMoving = false;
            return;
        }

        if (!wasMoving)
        {
            wasMoving = true;
            footstepTimer = 0f;

            if (footstepAudio != null)
                footstepAudio.Play();

            return;
        }

        footstepTimer += Time.deltaTime;

        if (footstepTimer >= footstepInterval)
        {
            footstepTimer = 0f;

            if (footstepAudio != null)
                footstepAudio.Play();
        }
    }
}