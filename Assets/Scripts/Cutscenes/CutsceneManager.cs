using UnityEngine;
using UnityEngine.Events;

public class CutsceneManager : MonoBehaviour
{
    [SerializeField] private UnityEvent[] events;

    public void InvokeEvent(int num)
    {
        events[num].Invoke();
    }
}
