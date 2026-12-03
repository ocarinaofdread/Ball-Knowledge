public enum HumanStateID
{
    ChasePlayer, 
    CatchPlayer,
    ChaseHuman,
    Dribble,
    Shoot,
    Wait
}
public interface HumanState
{
    void EnterState(HumanAgent agent);

    void ExitState(HumanAgent agent);

    HumanStateID GetStateID();

    void Update(HumanAgent agent);
}
