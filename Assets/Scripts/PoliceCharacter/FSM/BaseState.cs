using UnityEngine;

namespace PoliceCharacter.FSM
{
    public abstract class BaseState
    {
        public abstract void EnterState(EnemyAiStateManager stateManager);
        public abstract void UpdateState(EnemyAiStateManager stateManager);

        public abstract void ExitState(EnemyAiStateManager stateManager);
     
    }

}
