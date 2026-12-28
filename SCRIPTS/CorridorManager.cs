using UnityEngine;

public class CorridorManager : MonoBehaviour
{
    [Header("Repeating Section")]
    [SerializeField] private GameObject corridorTemplate;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Settings")]
    [SerializeField] private float sectionLength = 100f;

    private GameObject currentSection;

    private void Start()
    {
        if (corridorTemplate == null)
        {
            Debug.LogError("Corridor Template is not assigned!");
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
                Debug.LogError("Player with tag 'Player' was not found!");
                return;
            }
        }

        currentSection = GameObject.Find("Environment");

        if (currentSection == null)
        {
            Debug.LogError("Environment was not found!");
        }
    }

    public void SpawnNextSection()
    {
        if (currentSection == null)
        {
            Debug.LogError("Current corridor section is missing!");
            return;
        }

        Vector3 spawnPosition =
            currentSection.transform.position +
            Vector3.forward * sectionLength;

        GameObject newSection =
            Instantiate(
                corridorTemplate,
                spawnPosition,
                currentSection.transform.rotation
            );

        newSection.SetActive(true);

        currentSection = newSection;

        Debug.Log(
            "LOOP: COMPLETE CORRIDOR SECTION SPAWNED AT Z = " +
            spawnPosition.z
        );
    }
}