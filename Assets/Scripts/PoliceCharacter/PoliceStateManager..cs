using PoliceCharacter.States;
using UnityEngine;
using UnityEngine.AI;

namespace PoliceCharacter
{
    public class PoliceStateManager : MonoBehaviour
    {
        #region States
        [Header("Mouvemens States")]
        [HideInInspector] public PoliceBaseState CurrentState;
        [HideInInspector] public States.IdleState IdleState = new States.IdleState();
        [HideInInspector] public PatrolState PatrolState = new();
        [HideInInspector] public ChaseState ChaseState = new();
        [HideInInspector] public AttackState AttackState = new();
        #endregion

        [Header("Components")]
        public Animator Animator;
        [SerializeField] Transform Player;
        private NavMeshAgent agent;

        [Header("Settings AI")]
        public Transform[] patrolpoints;
        [HideInInspector] int currentpatrolpoints;
        void Start()
        {
           Animator = GetComponent<Animator>();
           agent = GetComponent<NavMeshAgent>();
            CurrentState = IdleState;
            SwitchState(CurrentState);
            currentpatrolpoints= 0;
        }

        void Update()
        {
            CurrentState.UpdateState(this);
        }

        public void SwitchState(PoliceBaseState newState)
        {
            CurrentState?.ExitState(this);
            CurrentState = newState;
            CurrentState.EnterState(this);
        }

        public void MoveToNextPatrolPoints()
        {
            //Verify if the patrol are not empty
            if (patrolpoints.Length == 0) return;
            agent.destination = patrolpoints[currentpatrolpoints].position;
            currentpatrolpoints = (currentpatrolpoints + 1) % patrolpoints.Length;
        }


    }

}
