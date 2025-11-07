using Unity.VisualScripting;

namespace PoliceCharacter.FSM.States
{
    public class DeathState : BaseState
    {
        readonly float _deathduration = 77.5f / 30f;
        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled=false;
            stateManager.Animator.SetTrigger("Death");
            stateManager.Animator.SetBool("isDeath", true);
            stateManager.StartCoroutine(stateManager.HandleDeathCoroutine());
            stateManager.DeathSound();
            stateManager.DestroyEnemy(_deathduration);
            SaveScript.Score += 6;
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
        }
    }
}