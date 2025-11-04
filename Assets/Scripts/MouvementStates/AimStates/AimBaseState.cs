using UnityEngine;
namespace MouvementStates.AimStates
{
    public abstract class AimBaseStates
    {
        public abstract void EnterState(CamManager aim);
        public abstract void UpdateState(CamManager aim);
        public abstract void ExitState(CamManager aim);
    }

}
