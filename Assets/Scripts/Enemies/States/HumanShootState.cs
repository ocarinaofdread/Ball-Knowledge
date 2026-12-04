using UnityEngine;

public class HumanShootState : HumanState
{
    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered shoot state");

        HumanAgent.WatchingBall = true;

        agent.handCollider.enabled = false;
        agent.playerTransform.GetComponent<PlayerScript>().Shoot(agent.shootTeleportPositionTransform, 
            agent.hoopToShootTransform.position,
            Random.Range(agent.config.shootHeightMinAdd, agent.config.shootHeightMaxAdd),
            Random.Range(agent.config.shootHorizontalMinAdd, agent.config.shootHorizontalMaxAdd),
            agent.config.shootForceMultiplier);

        agent.stateMachine.ChangeState(HumanStateID.Wait);
    }

    public void ExitState(HumanAgent agent)
    {
        if (agent.displayAgentWithBallReasons)
        {
            Debug.Log(agent.name + " shot the player. AgentWithBall set to null");
        }

        HumanAgent.AgentWithBall = null;
    }

    public HumanStateID GetStateID()
    {
        return HumanStateID.Shoot;
    }

    public void Update(HumanAgent agent)
    {
        
    }
}
