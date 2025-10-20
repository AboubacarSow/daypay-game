using UnityEngine;

public class WalkState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool("Walking", true);
        Debug.Log("We hit walkState");
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            mouvement.SwitchState(mouvement.RunState);
        }
        if (Input.GetKey(KeyCode.C))
        {
            mouvement.SwitchState(mouvement.CrouchState);
        }
        if (mouvement.direction.magnitude < 0.1f) mouvement.SwitchState(mouvement.IdleState);

        if (mouvement.verticalInput < 0) mouvement.currentSpeed = mouvement.walkBackSpeed;
        else mouvement.currentSpeed = mouvement.walkSpeed;
    }
    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool("Walking", false);
    }
}
