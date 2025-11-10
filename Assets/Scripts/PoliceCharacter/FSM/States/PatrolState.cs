using UnityEngine;


namespace PoliceCharacter.FSM.States
{
    public class PatrolState : BaseState
    {
    
        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = true;
            stateManager.Animator.CrossFade("Patrol", 0.1f);
            stateManager.MoveToNextPatrolPoints();
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = false;


        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
            if (stateManager.IsPlayerInRange(stateManager.RangeDetection))
            {
                stateManager.SwitchState(stateManager.ChaseState);
                return;
            }
            if(!stateManager.Agent.pathPending && stateManager.Agent.remainingDistance<0.3f)
            {
                stateManager.MoveToNextPatrolPoints();
                return;
            }
           
        }

    }
    
}