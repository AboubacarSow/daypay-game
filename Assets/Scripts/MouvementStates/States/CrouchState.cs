using UnityEngine;

public class CrouchState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool("Crouching", true);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            mouvement.SwitchState(mouvement.RunState);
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
        }
        if (mouvement.verticalInput < 0) mouvement.currentSpeed = mouvement.crouchBackSpeed;
        else mouvement.currentSpeed = mouvement.crouchSpeed;
    }
    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool("Crouching", false);
    }
}
