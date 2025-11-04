using UnityEngine;

namespace PoliceCharacter
{
    public abstract class PoliceBaseState
    {
        public abstract void EnterState(PoliceStateManager stateManager);
        public abstract void UpdateState(PoliceStateManager stateManager);
        public abstract void ExitState(PoliceStateManager stateManager);
    }

}
