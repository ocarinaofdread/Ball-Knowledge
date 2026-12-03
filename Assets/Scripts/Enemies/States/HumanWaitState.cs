using UnityEngine;

public class HumanWaitState : HumanState
{
    public void EnterState(HumanAgent agent)
    {
        if (agent.displayStateChanges) Debug.Log(agent.name + " Entered wait state");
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
            agent.stateMachine.ChangeState(HumanStateID.ChasePlayer);
        }
    }
}
