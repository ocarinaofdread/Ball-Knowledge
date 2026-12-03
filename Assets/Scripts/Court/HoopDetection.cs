using UnityEngine;

public class HoopDetection : MonoBehaviour
{
    [SerializeField] private bool isUpperBound;
    [SerializeField] private Collider otherBound;

    [Space(10)]
    [SerializeField] private bool scoringIsPointForPlayer;
    private Collider collider;
    private GameManager gameManager;

    private void Awake()
    {
        collider = GetComponent<Collider>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isUpperBound)
        {
            otherBound.isTrigger = true;

            if (scoringIsPointForPlayer)
            {
                gameManager.UpdateScore(1, 0);

                HumanAgent.PlayerScored = true;
                other.GetComponent<PlayerScript>().Scored();
            }
            else
            {
                gameManager.UpdateScore(0, 1);
            }
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && !isUpperBound)
        {
            collider.isTrigger = false;
        }
    }
}
