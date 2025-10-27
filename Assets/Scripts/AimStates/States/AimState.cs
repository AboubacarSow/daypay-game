using UnityEngine;

public class AimState : AimBaseState
{
    public override void EnterState(AimStateManager AimManager)
    {
        AimManager.Animator.SetBool(AimManager.AimID, AimManager.Input.aim);
        AimManager.CurrentFOV = AimManager.AdFOV;
    }
    public override void UpdateState(AimStateManager AimManager)
    {
        if (!AimManager.Input.aim && AimManager.CurrentState == AimManager.AimState)
        {
            AimManager.SwitchState(AimManager.HipState);
            Debug.Log("[HipState entered]");
            return;
        }
        Debug.Log("[Still on AimState]");


    }

    public override void ExitState(AimStateManager aim)
    {
        aim.Animator.SetBool(aim.AimID, false);
    }

}