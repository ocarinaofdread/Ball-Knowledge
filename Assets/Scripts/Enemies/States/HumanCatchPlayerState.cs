using UnityEngine;

public class HumanCatchPlayerState : HumanState
{
    private float transitionTimer;
    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered caught player state");

        agent.handCollider.enabled = true;

        agent.playerTransform.GetComponent<PlayerScript>().LockToEnemy(agent.transform, agent.teleportPositionTransform);

        HumanAgent.AgentWithBall = agent;
        HumanAgent.AgentWithBall.navMeshAgent.avoidancePriority = 49;
        transitionTimer = 0;
    }

    public void ExitState(HumanAgent agent)
    {
        
    }

    public HumanStateID GetStateID()
    {
        return HumanStateID.CatchPlayer;
    }

    public void Update(HumanAgent agent)
    {
        if (!agent.playerTransform.IsChildOf(agent.transform))
        {
            agent.handCollider.enabled = false;

            HumanAgent.AgentWithBall = null;
            agent.navMeshAgent.avoidancePriority = 50;
            agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
        }

        transitionTimer += Time.deltaTime;
        if (transitionTimer >= agent.config.catchToDribbleDelay)
        {
            agent.stateMachine.ChangeState(HumanStateID.Dribble);
        }
    }
}
