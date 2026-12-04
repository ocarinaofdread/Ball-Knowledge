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
        if (HumanAgent.PlayerScored && !agent.onOpposingTeam)
        {
            agent.stateMachine.ChangeState(HumanStateID.Wait);
            return;
        }

        if (HumanAgent.AgentWithBall != null && HumanAgent.AgentWithBall != agent)
        {
            if (agent.displayAgentWithBallReasons)
            {
                Debug.Log(agent.name + " detects AgentWithBall as not null. Switching to ChaseHuman");
            }

            agent.stateMachine.ChangeState(HumanStateID.ChaseHuman);
            return;
        }

        pathRefreshTimer += Time.deltaTime;
        if (pathRefreshTimer >= agent.config.pathResetDelay)
        {
            agent.navMeshAgent.SetDestination(
                Vector3.Scale(agent.playerTransform.position, new Vector3(1, 0, 1))
                + new Vector3(0, agent.transform.position.y, 0)
            );
            pathRefreshTimer = 0;
        }
    }
}
