using UnityEngine;

public class IdleRobberyState : RobberyBaseState
{
    public override void EnterState(RobberyStateManager robManager)
    {
    }

    public override void ExitState(RobberyStateManager robManager)
    {
       robManager.Animator.SetBool(robManager.RobId, robManager.Input.rob);
    }

    public override void UpdateState(RobberyStateManager robManager)
    {
        if (robManager.Input.rob && SupermarketBox.CanRob)
        {
            robManager.SwichtState(robManager.RobberyState);
        }
    }
}
