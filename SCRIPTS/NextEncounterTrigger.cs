using UnityEngine;

public class NextEncounterTrigger : MonoBehaviour
{
    [SerializeField] private DoorEncounter doorEncounter;

    private bool triggered = false;

    private void Awake()
    {
        doorEncounter =
            GetComponentInParent<DoorEncounter>();

        if (doorEncounter == null)
        {
            Debug.LogError(
                "NextEncounterTrigger: No DoorEncounter found in parent!"
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (doorEncounter == null)
            return;

        // Do not activate another encounter
        // after the player reaches the target score.
        if (ScoreManager.Instance != null &&
            ScoreManager.Instance.GetScore() >=
            ScoreManager.Instance.GetTargetScore())
        {
            Debug.Log(
                "TARGET REACHED — NEXT ENCOUNTER BLOCKED."
            );

            triggered = true;

            return;
        }

        triggered = true;

        doorEncounter.ActivateEncounter();

        Debug.Log(
            "PLAYER REACHED ENCOUNTER: " +
            doorEncounter.gameObject.name
        );
    }
}