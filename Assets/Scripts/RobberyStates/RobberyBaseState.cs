
public abstract class RobberyBaseState
{
    public abstract void EnterState(RobberyStateManager robberyStateManager);
    public abstract void UpdateState(RobberyStateManager robberyStateManager);
    public abstract void ExitState(RobberyStateManager robberyStateManager);
}