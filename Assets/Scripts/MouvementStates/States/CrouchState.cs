using UnityEngine;

public class CrouchState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.Animator.CrossFade(mouvement.Crouching, mouvement.CrossFadeDuration);
        mouvement.Animator.SetBool(mouvement.Crouching, true);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            mouvement.SwitchState(mouvement.RunState);
            return;
        }

        if (Input.GetKeyUp(KeyCode.C))
        {
            if (mouvement.direction.magnitude < 0.1f)
            {
                mouvement.SwitchState(mouvement.IdleState);
            }
            else
            {
                mouvement.SwitchState(mouvement.WalkState);
            }

            return;
        }
        if (mouvement.verticalInput < 0) mouvement.currentSpeed = mouvement.crouchBackSpeed;
        else mouvement.currentSpeed = mouvement.crouchSpeed;
    }
    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool(mouvement.Crouching, false);
    }
}
