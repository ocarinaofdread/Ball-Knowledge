using UnityEngine;

public class HumanChaseHumanState : HumanState
{
    private float pathRefreshTimer;

    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered chase human state");

        pathRefreshTimer = 0.0f;
        agent.navMeshAgent.stoppingDistance = agent.config.humanStoppingDistance;
    }

    public void ExitState(HumanAgent agent)
    {

    }

    public HumanStateID GetStateID()
    {
        return HumanStateID.ChaseHuman;
    }

    public void Update(HumanAgent agent)
    {
        if (HumanAgent.AgentWithBall == null)
        {
            agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
            return;
        }

        pathRefreshTimer += Time.deltaTime;
        if (pathRefreshTimer >= agent.config.pathResetDelay)
        {
            agent.navMeshAgent.SetDestination(HumanAgent.AgentWithBall.transform.position);
            pathRefreshTimer = 0;
        }
    }
}
