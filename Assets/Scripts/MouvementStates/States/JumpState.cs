using UnityEngine;


public class JumpState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.SetJumpSpeed(mouvement);

        mouvement.Animator.CrossFade(mouvement.Jump, mouvement.CrossFadeDuration);
        mouvement.Animator.SetBool(mouvement.Jump,true);

        mouvement.Velocity.y = Mathf.Sqrt(mouvement.JumpForce * -2f * mouvement.PlayerGravity);
    }

    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool(mouvement.Jump, false);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        // Quand le perso commence à redescendre
        if (mouvement.Velocity.y < 0)
        {
            mouvement.SwitchState(mouvement.InAirState);
        }
    }
}
