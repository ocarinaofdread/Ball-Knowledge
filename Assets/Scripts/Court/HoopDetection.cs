using UnityEngine;

public class HoopDetection : MonoBehaviour
{
    [SerializeField] private bool isUpperBound;
    [SerializeField] private Collider otherBound;

    [Space(10)]
    [SerializeField] private bool scoringIsPointForPlayer;

    [Space(10)]
    [SerializeField] private AudioClip playerScoreSFX;
    [SerializeField] private AudioClip enemyScoreSFX;

    private Collider collider;
    private GameManager gameManager;
    private AudioSource audioSource;

    private void Awake()
    {
        collider = GetComponent<Collider>();
        gameManager = FindAnyObjectByType<GameManager>();
        audioSource = GetComponent<AudioSource>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isUpperBound)
        {
            otherBound.isTrigger = true;

            if (scoringIsPointForPlayer)
            {
                audioSource.PlayOneShot(playerScoreSFX);
                gameManager.UpdateScore(1, 0);

                HumanAgent.PlayerScored = true;
                other.GetComponent<PlayerScript>().Scored();
            }
            else
            {
                audioSource.PlayOneShot(enemyScoreSFX);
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
