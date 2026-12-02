using UnityEngine;
using UnityEngine.AI;

public class Human : MonoBehaviour
{
    [SerializeField] private GameObject teleportPosition;
    [SerializeField] private float pathRefreshDelay = 0.5f;
    private PlayerScript player;
    private NavMeshAgent agent;

    private bool hasPlayer;
    private float pathRefreshTimer;

    private void Awake()
    {
        player = FindAnyObjectByType<PlayerScript>();
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (hasPlayer)
        {
            if (!player.transform.IsChildOf(transform))
            {
                hasPlayer = false;
                pathRefreshTimer = 0;
            }
        }
        else
        {
            pathRefreshTimer += Time.deltaTime;
            
            if (pathRefreshTimer >= pathRefreshDelay)
            {
                agent.SetDestination(player.transform.position);
                pathRefreshTimer = 0;
            }
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.LockToEnemy(transform, teleportPosition.transform);
            hasPlayer = true;
        }
    }
}
