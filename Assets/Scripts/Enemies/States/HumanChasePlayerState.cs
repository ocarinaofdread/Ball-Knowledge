using UnityEngine;
using UnityEngine.UIElements;

public class HumanChasePlayerState : HumanState
{
    private float pathRefreshTimer;

    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered chase player state");

        pathRefreshTimer = 0.0f;
        agent.navMeshAgent.stoppingDistance = agent.config.ballStoppingDistance;
    }

    public void ExitState(HumanAgent agent)
    {
        
    }

    public HumanStateID GetStateID()
    {
        return HumanStateID.ChasePlayer;
    }

    public void Update(HumanAgent agent)
    {
        if (HumanAgent.AgentWithBall != null && HumanAgent.AgentWithBall != agent)
        {
            agent.stateMachine.ChangeState(HumanStateID.ChaseHuman);
            return;
        }

        pathRefreshTimer += Time.deltaTime;
        if (pathRefreshTimer >= agent.config.pathResetDelay)
        {
            agent.navMeshAgent.SetDestination(agent.playerTransform.position);
            pathRefreshTimer = 0;
        }
    }
}
