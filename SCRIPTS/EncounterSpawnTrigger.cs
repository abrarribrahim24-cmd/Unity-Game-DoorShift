using UnityEngine;

public class EncounterSpawnTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log(
            "PLAYER PASSED OLD ENCOUNTER SPAWN TRIGGER."
        );
    }
}