using UnityEngine;

public class HalfCourtDetection : MonoBehaviour
{
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && HumanAgent.PlayerScored)
        {
            other.GetComponent<PlayerScript>().HalfCourt();
        }
    }
}
