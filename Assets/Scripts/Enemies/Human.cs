using UnityEngine;

public class Human : MonoBehaviour
{
    [SerializeField] private GameObject teleportPosition;
    private PlayerScript player = null;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player = (player != null) ? player : other.GetComponent<PlayerScript>();

            player.LockToEnemy(transform, teleportPosition.transform);
        }
    }
}
