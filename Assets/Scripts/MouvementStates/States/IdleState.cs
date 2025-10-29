using UnityEngine;
public class IdleState : MouvementBaseState
{
        public override void EnterState(MouvementStateManager mouvement)
        {
            mouvement.Animator.CrossFade(mouvement.Idle, mouvement.CrossFadeDuration);
            mouvement.Animator.SetBool(mouvement.Idle, true);
        }

        public override void UpdateState(MouvementStateManager mouvement)
        {
            mouvement.HandleMouvementState();

        }
        public override void ExitState(MouvementStateManager mouvement)
        {
            mouvement.Animator.SetBool(mouvement.Idle, false);
        }
    }



