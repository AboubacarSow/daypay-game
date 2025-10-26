using UnityEngine;

public class RunState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.Animator.CrossFade(mouvement.Running,mouvement.CrossFadeDuration);
        mouvement.Animator.SetBool(mouvement.Running, true);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (Input.GetKeyUp(KeyCode.LeftShift)) { mouvement.SwitchState(mouvement.WalkState); return; }

        else if (mouvement.direction.magnitude < 0.1f) mouvement.SwitchState(mouvement.WalkState);
        else if (Input.GetKeyDown(KeyCode.Space) && mouvement.IsGrounded())
            mouvement.SwitchState(mouvement.JumpStartState);


        if (mouvement.verticalInput < 0) mouvement.currentSpeed = mouvement.runBackSpeed;
        else mouvement.currentSpeed = mouvement.runSpeed;
    }

    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool(mouvement.Running, false);
    }
}
