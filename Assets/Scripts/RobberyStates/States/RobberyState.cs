using UnityEngine;
public class RobberyState : RobberyBaseState
{
    public override void EnterState(RobberyStateManager robManager)
    {
        robManager.Animator.SetBool(robManager.RobId, robManager.Input.rob);
        SaveScript.Score += 150;
        Debug.Log("You're pressing the [E] keyword");
    }

    public override void ExitState(RobberyStateManager robManager)
    {
        robManager.Animator.SetBool(robManager.RobId, robManager.Input.rob);
        Debug.Log("You quit the Robbery State");

    }

    public override void UpdateState(RobberyStateManager robManager)
    {
        if (!robManager.Input.rob)
        {
            robManager.SwichtState(robManager.IdleState);
            Debug.Log("You quit the Robbery State");

        }
    }
}
