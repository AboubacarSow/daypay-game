namespace PoliceCharacter.FSM.States
{
    public class DeathState : BaseState
    {
        public override void EnterState(EnemyAiStateManager stateManager)
        {
            stateManager.Agent.enabled=false;
            stateManager.Animator.SetTrigger("Death");
            stateManager.Animator.SetBool("isDeath", true);
            stateManager.StartCoroutine(stateManager.HandleDeathCoroutine());
        }

        public override void ExitState(EnemyAiStateManager stateManager)
        {
        }

        public override void UpdateState(EnemyAiStateManager stateManager)
        {
        }
    }
}