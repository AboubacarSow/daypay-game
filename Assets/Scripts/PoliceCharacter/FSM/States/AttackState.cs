

using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

namespace PoliceCharacter.FSM.States
{
    public class AttackState : BaseState
    {
        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = false;
            stateManager.Animator.CrossFade("Attack", 0.3f);
            stateManager.transform.LookAt(stateManager.LookAt);
            stateManager.NavObstacle.enabled = true;
            stateManager.StartCoroutine(stateManager.HandleDeathCoroutine());
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = true;
            stateManager.NavObstacle.enabled=false;
            if (!stateManager.IsBloodDistroyed)
                stateManager.aimManager.DistroyBlood();
            
        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
            Vector3 direction = (stateManager.Player.position - stateManager.transform.position).normalized;
            direction.y = 0f; 

            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                stateManager.transform.rotation = Quaternion.Slerp(
                    stateManager.transform.rotation,
                    lookRotation,
                    Time.deltaTime * 5f 
                );
                if (stateManager.IsPlayerInRange(stateManager.AttackRange)) return;
            }

            if (!stateManager.IsPlayerInRange(stateManager.AttackRange))
            {
                stateManager.SwitchState(stateManager.ChaseState);
            }
            
        }

       
    }
    
}