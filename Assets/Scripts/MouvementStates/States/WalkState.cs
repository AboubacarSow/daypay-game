using UnityEngine;

public class WalkState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.Animator.CrossFade(mouvement.Walking, mouvement.CrossFadeDuration);
        mouvement.Animator.SetBool(mouvement.Walking, true);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            mouvement.SwitchState(mouvement.RunState);
            return;
        }
        else if (Input.GetKey(KeyCode.C))
        {
            mouvement.SwitchState(mouvement.CrouchState);
            return;
        }
        if (mouvement.direction.magnitude < 0.1f)
        {
            mouvement.SwitchState(mouvement.IdleState);
            return;
        }
        else if(Input.GetKeyDown(KeyCode.Space)&& mouvement.IsGrounded())
            mouvement.SwitchState(mouvement.JumpStartState);
        else if (mouvement.direction.magnitude < 0.1f) mouvement.SwitchState(mouvement.IdleState);

        if (mouvement.verticalInput < 0) { 
            mouvement.currentSpeed = mouvement.walkBackSpeed;
        }
        else mouvement.currentSpeed = mouvement.walkSpeed;
    }
    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool(mouvement.Walking, false);
    }
}
