using UnityEngine;
using UnityEngine.AI;

public class HumanDribbleState : HumanState
{
    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered dribble state");

        agent.navMeshAgent.SetDestination(agent.hoopToShootTransform.position);
        agent.navMeshAgent.stoppingDistance = agent.config.hoopStoppingDistance;
    }

    public void ExitState(HumanAgent agent)
    {
        
    }

    public HumanStateID GetStateID()
    {
        return HumanStateID.Dribble;
    }

    public void Update(HumanAgent agent)
    {
        if (!agent.playerTransform.IsChildOf(agent.transform))
        {
            agent.handCollider.enabled = false;
            HumanAgent.AgentWithBall = null;
            agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
        }

        if (agent.navMeshAgent.remainingDistance <= agent.config.hoopStoppingDistance 
            && (!agent.navMeshAgent.hasPath || agent.navMeshAgent.velocity.sqrMagnitude == 0f))
        {
            agent.stateMachine.ChangeState(HumanStateID.Shoot);
        }
    }
}