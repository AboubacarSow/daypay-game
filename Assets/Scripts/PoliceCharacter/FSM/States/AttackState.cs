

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
            //stateManager.MinionCol.enabled = true;
            stateManager.Animator.CrossFade("Attack", 0.1f);
            stateManager.transform.LookAt(stateManager.LookAt);
            stateManager.NavObstacle.enabled = true;
    
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = true;
            stateManager.NavObstacle.enabled=false;
            if (!stateManager.IsBloodDistroyed)
                stateManager.aimManager.DistroyBlood();
            //stateManager.MinionCol.enabled= false;  

        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
            Vector3 direction = (stateManager.Player.position - stateManager.transform.position).normalized;
            direction.y = 0f; // prevent tilting up/down

            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                stateManager.transform.rotation = Quaternion.Slerp(
                    stateManager.transform.rotation,
                    lookRotation,
                    Time.deltaTime * 5f // rotation speed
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