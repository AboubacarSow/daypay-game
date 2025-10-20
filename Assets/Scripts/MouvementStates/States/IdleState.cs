using UnityEngine;

public class IdleState : MouvementBaseState
{
    public override void EnterState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool("Idle", true);
    }

    public override void UpdateState(MouvementStateManager mouvement)
    {
        mouvement.HandleMouvementState();
    }
    public override void ExitState(MouvementStateManager mouvement)
    {
        mouvement.Animator.SetBool("Idle", false);
    }
}
