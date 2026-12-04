using UnityEngine;
using UnityEngine.Rendering;

public class SortingGroupSetter : MonoBehaviour
{
    [SerializeField] private Transform transformToTrack;
    private SortingGroup group;

    private void Awake()
    {
        group = GetComponentInChildren<SortingGroup>();
    }

    private void Update()
    {
        group.sortingOrder = (transform.position.y < transformToTrack.position.y) ? 1 : 3;
    }

}
