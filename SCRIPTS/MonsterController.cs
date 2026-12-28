using UnityEngine;

public class MonsterController : MonoBehaviour
{
    public GameObject player;
    public float moveSpeed = 2f;

    private bool playerDetected = false;
    private bool hunting = false;

    public void StartHunt()
    {
        hunting = true;

        Debug.Log("MONSTER: Hunt started!");
    }

    public void StopHunt()
    {
        hunting = false;

        Debug.Log("MONSTER: Hunt stopped!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == player)
        {
            playerDetected = true;

            Debug.Log("MONSTER: Player detected!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == player)
        {
            playerDetected = false;

            Debug.Log("MONSTER: Player left detection range.");
        }
    }

    private void Update()
    {
        if (hunting && playerDetected)
        {
            Vector3 targetPosition = new Vector3(
                player.transform.position.x,
                transform.position.y,
                player.transform.position.z
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );
        }
    }
}