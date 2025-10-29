using UnityEngine;

public class HipFireState : AimBaseState
{
    public override void EnterState(AimStateManager aimStateManager)
    {
        aimStateManager.Animator.SetBool(aimStateManager.AimID,aimStateManager.Input.aim);
        aimStateManager.CurrentFOV = aimStateManager.HipFov;
    }

    public override void ExitState(AimStateManager aimStateManager)
    {
    }

    public override void UpdateState(AimStateManager AimManager)
    {
        if (!AimManager.Input.aim && AimManager.CurrentState != AimManager.HipState)
        {
            AimManager.SwitchState(AimManager.HipState);
            Debug.Log("[HipState entered]");
        }
        else if(AimManager.Input.aim && AimManager.CurrentState != AimManager.AimState)
        {
            AimManager.SwitchState(AimManager.AimState);
            Debug.Log("[AimState entered]");

        }

    }
}