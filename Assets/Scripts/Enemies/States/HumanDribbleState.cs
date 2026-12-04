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
            if (agent.displayAgentWithBallReasons)
            {
                Debug.Log(agent.name + " no longer detects player as child. AgentWithBall set to null");
            }

            agent.handCollider.enabled = false;
            HumanAgent.AgentWithBall = null;
            agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
            return;
        }

        if (agent.navMeshAgent.remainingDistance <= agent.config.hoopStoppingDistance 
            && (!agent.navMeshAgent.hasPath || agent.navMeshAgent.velocity.sqrMagnitude == 0f))
        {
            agent.stateMachine.ChangeState(HumanStateID.Shoot);
            return;
        }

        agent.playerTransform.position = new Vector3(
            agent.teleportPositionTransform.position.x,
            agent.playerTransform.position.y,
            agent.teleportPositionTransform.position.z
        );
    }
}