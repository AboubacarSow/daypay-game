using UnityEngine;
namespace PoliceCharacter.FSM.States
{
    public class ChaseState : BaseState
    {
        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = true;
            stateManager.Agent.SetDestination(stateManager.Player.position);
            stateManager.Animator.CrossFade("Chase", 0.1f);
            stateManager.isChaseStarted = true; 
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = false;
        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
            var isInRange = stateManager.distanceToPlayer +0.2f < stateManager.AttackRange;
            Debug.Log($"Distance to player is:[{isInRange}]");
            Debug.Log($"DT=[{stateManager.distanceToPlayer}] - AttackRange=[{stateManager.AttackRange}]");
            if (isInRange==true)
            {
                
                stateManager.SwitchState(stateManager.AttackState);
              
                
            }
            else if(!stateManager.IsPlayerInRange(stateManager.RangeDetection))
            {
                stateManager.SwitchState(stateManager.PatrolState);
                return;
            }
            else
            {
                stateManager.Agent.SetDestination(stateManager.Player.position);

            }
        }

      

    }
    
}