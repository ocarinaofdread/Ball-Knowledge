using UnityEngine;
using UnityEngine.AI;

public class HumanAgent : MonoBehaviour
{
    public static HumanAgent AgentWithBall = null;
    public static bool WatchingBall;
    public static bool PlayerScored;

    // Publically-Accessible Fields
    [HideInInspector()] public HumanStateMachine stateMachine;
    public Transform playerTransform;
    public Transform teleportPositionTransform;
    public Transform shootTeleportPositionTransform;
    public Transform hoopToShootTransform;
    public Collider handCollider;
    public NavMeshAgent navMeshAgent;
    public HumanConfig config;
    public bool onOpposingTeam;

    [Header("Debug")]
    public bool displayStateChanges;
    public bool displayAgentWithBallReasons;

    // Inspector Fields
    [SerializeField] private HumanStateID initialState;

    // Private Fields
    

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();

        stateMachine = new HumanStateMachine(this);
        stateMachine.RegisterState(new HumanChasePlayerState());
        stateMachine.RegisterState(new HumanCatchPlayerState());
        stateMachine.RegisterState(new HumanDribbleState());
        stateMachine.RegisterState(new HumanChaseHumanState());
        stateMachine.RegisterState(new HumanShootState());
        stateMachine.RegisterState(new HumanWaitState());

        stateMachine.ChangeState(initialState);
    }

    void Update()
    {
        stateMachine.Update();
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && stateMachine.currentState == HumanStateID.ChasePlayer)
        {

            stateMachine.ChangeState(HumanStateID.CatchPlayer);
        }
    }
}
