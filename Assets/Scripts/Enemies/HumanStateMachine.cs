using UnityEngine;

public class HumanStateMachine
{
    [SerializeField] private HumanState[] states;
    [SerializeField] private HumanAgent agent;
    public HumanStateID currentState;

    public HumanStateMachine(HumanAgent agent)
    {
        this.agent = agent;
        int numStates = System.Enum.GetNames(typeof(HumanStateID)).Length;
        states = new HumanState[numStates];
    }

    public void RegisterState(HumanState state)
    {
        states[(int)state.GetStateID()] = state;
    }

    public HumanState GetState(HumanStateID stateID)
    {
        return states[(int)stateID];
    }

    public void Update()
    {
        GetState(currentState)?.Update(agent);
    }

    public void ChangeState(HumanStateID newStateID)
    {
        GetState(currentState)?.ExitState(agent);
        currentState = newStateID;
        GetState(currentState)?.EnterState(agent);

        if (GetState(currentState) == null)
        {
            Debug.LogWarning(agent.name + " was called with unregistered state " + newStateID);
        }
    }
}
