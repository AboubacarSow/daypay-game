using UnityEngine;

public class FreeFallState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        if (mouvement.PreviousState == mouvement.InAirState)
        {
            mouvement.Animator.CrossFade(mouvement.Grounded,mouvement.CrossFadeDuration);
            mouvement.Animator.SetBool(mouvement.Grounded,true);
        }
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (mouvement.IsGrounded())
        {
            if (mouvement.direction.magnitude > 0.1f)
            {
                if (Input.GetKey(KeyCode.LeftShift))
                    mouvement.SwitchState(mouvement.RunState);
                else
                    mouvement.SwitchState(mouvement.WalkState);
            }
            else
            {
                mouvement.SwitchState(mouvement.IdleState);
            }

        }
    }
    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool(mouvement.Grounded,false);   
    }
}