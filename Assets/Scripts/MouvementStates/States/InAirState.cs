public class InAirState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.SetJumpSpeed(mouvement);
        mouvement.Animator.CrossFade(mouvement.FreeFall, mouvement.CrossFadeDuration);
        mouvement.Animator.SetBool(mouvement.FreeFall,true);
    }

    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool(mouvement.FreeFall, false);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        if (mouvement.IsGrounded())
        {
            mouvement.SwitchState(mouvement.FreeFallState);
        }
    }
}
