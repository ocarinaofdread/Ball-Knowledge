using UnityEngine;

public class HumanWaitState : HumanState
{
    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered wait state");

        agent.navMeshAgent.ResetPath();
    }

    public void ExitState(HumanAgent agent)
    {
        
    }

    public HumanStateID GetStateID()
    {
        return HumanStateID.Wait;
    }

    public void Update(HumanAgent agent)
    {
        if (!HumanAgent.WatchingBall)
        {
            if (HumanAgent.PlayerScored)
            {
                if (!agent.onOpposingTeam)
                {
                    return;
                }
            }

            agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
        }
    }
}
