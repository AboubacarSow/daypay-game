
using UnityEngine;
namespace PoliceCharacter.FSM.States
{
    public class OnShootState : BaseState
    {
        private readonly float onshootstateDuration = 42f / 30f;
        private readonly float frameDuration = 1 / 30f;
        float timer ;

        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled= false;
            stateManager.Animator.CrossFade("Shoot", 0.01f);
            timer = 0;
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = true;
        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
            if(timer > onshootstateDuration)
            {
               
                stateManager.SwitchState(stateManager.PreviousState);
            }
            else
            {
                timer += frameDuration;
            }

        }
    }

}