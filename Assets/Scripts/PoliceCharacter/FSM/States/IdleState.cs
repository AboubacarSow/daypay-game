

using System;
using UnityEngine;

namespace PoliceCharacter.FSM.States
{
    public class IdleState : BaseState
    {
        private float _idleTimer;
        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled=false;
            stateManager.Animator.CrossFade("Idle", 0.1f);
            _idleTimer = 0f;
            Debug.Log("Idle state hitted");
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled = true;

        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
            _idleTimer += Time.deltaTime;

            if(_idleTimer>=stateManager.IdleDuration)
            {
                stateManager.SwitchState(stateManager.PatrolState);
                return;
            }
            if (stateManager.IsPlayerInRange(stateManager.RangeDetection))
            {
                stateManager.SwitchState(stateManager.ChaseState);
                return;
            }
        }

    }
    
}