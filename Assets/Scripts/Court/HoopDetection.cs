using UnityEngine;

public class HoopDetection : MonoBehaviour
{
    [SerializeField] private bool isUpperBound;
    [SerializeField] private Collider otherBound;
    private Collider collider;

    private void Awake()
    {
        collider = GetComponent<Collider>();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && isUpperBound)
        {
            otherBound.isTrigger = true;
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
