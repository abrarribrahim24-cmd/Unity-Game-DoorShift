using UnityEngine;

public class LoopSpawnTrigger : MonoBehaviour
{
    [SerializeField] private CorridorManager corridorManager;

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered)
            return;

        if (!other.CompareTag("Player"))
            return;

        triggered = true;

        if (corridorManager != null)
        {
            corridorManager.SpawnNextSection();
        }

        Debug.Log("LOOP TRIGGER: NEXT COMPLETE SECTION SPAWNED!");
    }
}