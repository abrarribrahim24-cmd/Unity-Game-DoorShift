using UnityEngine;
using TMPro;
using System.Collections;

public class DoorInteraction : MonoBehaviour
{
    [Header("Door Identity")]
    [SerializeField] private string doorName = "Unknown";
    [SerializeField] private int doorNumber = 10;

    [Header("Door Label")]
    [SerializeField] private TMP_Text doorLabel;

    [Header("Door Result")]
    [SerializeField] private bool isCorrectDoor = false;
    [SerializeField] private bool isFinalDoor = false;

    [Header("Door")]
    [SerializeField] private Transform doorHinge;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openSpeed = 2f;

    [Header("Encounter")]
    [SerializeField] private DoorEncounter doorEncounter;

    [Header("Wrong Door Text")]
    [SerializeField] private WrongDoorText wrongDoorText;

    [Header("Interaction Side")]
    [SerializeField] private Transform player;

    private bool isOpen = false;
    private Quaternion closedRotation;

    public void SetCorrectDoor(bool correct)
    {
        isCorrectDoor = correct;
    }

    public void SetDoorEncounter(DoorEncounter encounter)
    {
        doorEncounter = encounter;
    }

    public void SetDoorDisplay(string newName, int newNumber)
    {
        doorName = newName;
        doorNumber = newNumber;

        if (doorLabel != null)
        {
            doorLabel.text =
                doorNumber + " - " + doorName;
        }
    }

    public void ResetForNewEncounter()
    {
        isOpen = false;
        isCorrectDoor = false;
        isFinalDoor = false;

        if (doorHinge != null)
        {
            doorHinge.localRotation =
                closedRotation;
        }
    }

    private void Awake()
    {
        if (doorHinge == null)
        {
            doorHinge =
                transform.Find("DoorHinge");
        }

        // Only use hierarchy as a fallback.
        // DoorEncounter will explicitly assign the
        // correct owner when the encounter is set up.
        if (doorEncounter == null)
        {
            doorEncounter =
                GetComponentInParent<DoorEncounter>();
        }

        if (wrongDoorText == null)
        {
            wrongDoorText =
                FindFirstObjectByType<WrongDoorText>(
                    FindObjectsInactive.Include
                );
        }

        if (doorLabel == null)
        {
            doorLabel =
                GetComponentInChildren<TMP_Text>(true);
        }

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player =
                    playerObject.transform;
            }
        }

        if (doorHinge != null)
        {
            closedRotation =
                doorHinge.localRotation;
        }
    }

    public void Interact()
    {
        if (GameEnding.Instance != null &&
            GameEnding.Instance.IsEndingStarted &&
            !isFinalDoor)
        {
            return;
        }

        if (isOpen)
            return;

        // IMPORTANT:
        // Do NOT replace doorEncounter with
        // GetComponentInParent here.
        //
        // DoorEncounter explicitly assigns the correct
        // encounter when it sets up the doors.

        if (doorEncounter == null)
        {
            Debug.LogError(
                "DoorInteraction: DoorEncounter is missing on " +
                gameObject.name
            );

            return;
        }

        if (!doorEncounter.CanChooseDoor())
        {
            Debug.Log(
                "Door is currently inactive: " +
                doorName
            );

            return;
        }

        if (!IsPlayerOnFrontSide())
        {
            Debug.Log(
                "DOOR BLOCKED: Player is on the wrong side."
            );

            return;
        }

        Debug.Log(
            "DOOR CLICKED: " +
            doorName +
            " (" +
            doorNumber +
            ")"
        );

        doorEncounter.CompleteEncounter();

        isOpen = true;

        ScoreFeedback feedback =
            FindFirstObjectByType<ScoreFeedback>(
                FindObjectsInactive.Include
            );

        if (isCorrectDoor)
        {
            int reward =
                Random.Range(10, 100);

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddPositiveScore(
                    reward
                );
            }

            if (feedback != null)
            {
                feedback.ShowGain(reward);
            }

            Debug.Log(
                "CORRECT DOOR: " +
                doorName +
                " | REWARD: +" +
                reward
            );

            // If this correct door reaches the target,
            // it becomes the final door.
            if (ScoreManager.Instance != null &&
                ScoreManager.Instance.GetScore() >=
                ScoreManager.Instance.GetTargetScore())
            {
                isFinalDoor = true;

                Debug.Log(
                    "FINAL DOOR ACTIVATED: " +
                    doorName +
                    " | OWNER ENCOUNTER: " +
                    doorEncounter.gameObject.name
                );
            }
        }
        else
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.ApplyWrongPenalty(
                    doorNumber
                );
            }

            if (feedback != null)
            {
                feedback.ShowPenalty(
                    doorNumber
                );
            }

            if (wrongDoorText != null)
            {
                StartCoroutine(
                    ShowWrongDoorTextAfterPenalty(
                        feedback
                    )
                );
            }

            Debug.Log(
                "WRONG DOOR: " +
                doorName +
                " | PENALTY: -" +
                doorNumber
            );
        }

        AudioSource audioSource =
            GetComponent<AudioSource>();

        if (audioSource != null)
        {
            audioSource.Play();
        }

        StartCoroutine(OpenDoor());
    }

    private bool IsPlayerOnFrontSide()
    {
        if (player == null)
            return true;

        Vector3 directionToPlayer =
            player.position -
            transform.position;

        float frontDot =
            Vector3.Dot(
                transform.forward,
                directionToPlayer
            );

        return frontDot > 0f;
    }

    private IEnumerator ShowWrongDoorTextAfterPenalty(
        ScoreFeedback feedback
    )
    {
        float voiceDuration = 0f;

        if (feedback != null)
        {
            voiceDuration =
                feedback.GetPenaltyVoiceDuration();
        }

        yield return new WaitForSeconds(
            voiceDuration
        );

        if (wrongDoorText != null)
        {
            wrongDoorText.ShowRandomLine();
        }
    }

    private IEnumerator OpenDoor()
    {
        if (doorHinge == null)
        {
            Debug.LogError(
                "DoorInteraction: Door Hinge is missing on " +
                gameObject.name
            );

            yield break;
        }

        Quaternion startRotation =
            doorHinge.localRotation;

        Quaternion targetRotation =
            startRotation *
            Quaternion.Euler(
                0f,
                openAngle,
                0f
            );

        float time = 0f;

        while (time < 1f)
        {
            time +=
                Time.deltaTime *
                openSpeed;

            doorHinge.localRotation =
                Quaternion.Slerp(
                    startRotation,
                    targetRotation,
                    time
                );

            yield return null;
        }

        doorHinge.localRotation =
            targetRotation;

        // Only the door that actually reaches
        // 45,000 becomes the final door.
        if (isFinalDoor)
        {
            StartCoroutine(
                WaitForPlayerToEnterFinalArea()
            );
        }
    }

    private IEnumerator WaitForPlayerToEnterFinalArea()
    {
        if (player == null)
            yield break;

        Debug.Log(
            "FINAL DOOR OPEN — WAITING FOR PLAYER TO WALK THROUGH."
        );

        yield return new WaitForSeconds(0.25f);

        while (true)
        {
            if (GameEnding.Instance == null)
                yield break;

            if (!GameEnding.Instance.IsEndingStarted)
                yield break;

            if (!IsPlayerOnFrontSide())
            {
                Debug.Log(
                    "PLAYER WALKED THROUGH FINAL DOOR!"
                );

                Debug.Log(
                    "FINAL DOOR OWNER ENCOUNTER: " +
                    (doorEncounter != null
                        ? doorEncounter.gameObject.name
                        : "NULL")
                );

                GameEnding.Instance.PlayerReachedFinalArea(
                    doorEncounter
                );

                yield break;
            }

            yield return null;
        }
    }
}