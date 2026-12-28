using UnityEngine;

public class EncounterManager : MonoBehaviour
{
    [Header("Encounter")]
    [SerializeField] private DoorEncounter doorEncounter;
    [SerializeField] private DoorEncounter encounterTemplate;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Spawning")]
    [SerializeField] private float sectionLength = 300f;

    private void Start()
    {
        if (doorEncounter == null)
        {
            Debug.LogError("Door Encounter is not assigned!");
            return;
        }

        if (encounterTemplate == null)
        {
            Debug.LogError("Encounter Template is not assigned!");
            return;
        }

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
            else
            {
                Debug.LogError(
                    "Player with tag 'Player' was not found!"
                );

                return;
            }
        }

        doorEncounter.ActivateEncounter();

        Debug.Log("Encounter Manager started.");
    }

    public void SpawnNextEncounter()
    {
        if (doorEncounter == null)
        {
            Debug.LogError("Current Door Encounter is missing!");
            return;
        }

        if (encounterTemplate == null)
        {
            Debug.LogError("Encounter Template is missing!");
            return;
        }

        // Put the next encounter at the same position
        // inside the next corridor section.
        Vector3 spawnPosition =
            doorEncounter.transform.position +
            Vector3.forward * sectionLength;

        DoorEncounter newEncounter =
            Instantiate(
                encounterTemplate,
                spawnPosition,
                doorEncounter.transform.rotation
            );

        newEncounter.gameObject.SetActive(true);

        newEncounter.SetupRandomDoors();

        // Newly spawned encounter is immediately usable.
        newEncounter.ActivateEncounter();

        doorEncounter = newEncounter;

        Debug.Log(
            "NEXT DOOR ENCOUNTER SPAWNED AT Z = " +
            spawnPosition.z
        );
    }
}