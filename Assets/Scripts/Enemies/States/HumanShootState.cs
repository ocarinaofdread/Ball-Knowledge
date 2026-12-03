using UnityEngine;

public class HumanShootState : HumanState
{
    public void EnterState(HumanAgent agent)
    {
        agent.playerTransform.GetComponent<PlayerScript>().Shoot(agent.shootTeleportPositionTransform, 
            agent.hoopToShootTransform.position,
            Random.Range(agent.config.shootHeightMinAdd, agent.config.shootHeightMaxAdd),
            Random.Range(agent.config.shootHorizontalMinAdd, agent.config.shootHorizontalMaxAdd),
            agent.config.shootForceMultiplier);

        agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
    }

    public void ExitState(HumanAgent agent)
    {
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
