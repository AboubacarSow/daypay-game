using UnityEngine;

public class AimState : AimBaseState
{
    public override void EnterState(AimStateManager aimStateManager)
    {
        aimStateManager.Animator.SetBool(aimStateManager.AimID, aimStateManager.Input.aim);
        aimStateManager.CurrentFOV = aimStateManager.AdFOV;
    }
    public override void UpdateState(AimStateManager AimManager)
    {
        if (!AimManager.Input.aim && AimManager.CurrentState == AimManager.AimState)
        {
            AimManager.SwitchState(AimManager.HipState);
            return;
        }
        


    }

    public override void ExitState(AimStateManager aim)
    {
        aim.Animator.SetBool(aim.AimID, false);
    }

}