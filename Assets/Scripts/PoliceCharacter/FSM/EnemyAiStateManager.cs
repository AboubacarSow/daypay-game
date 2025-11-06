using PoliceCharacter.FSM.States;
using UnityEngine;
using UnityEngine.AI;

namespace PoliceCharacter.FSM
{
    public class EnemyAiStateManager : MonoBehaviour
    {
        #region States
        [Header("Mouvemens States")]
        [HideInInspector] public BaseState CurrentState;
        [HideInInspector] public States.IdleState IdleState = new States.IdleState();
        [HideInInspector] public PatrolState PatrolState = new();
        [HideInInspector] public ChaseState ChaseState = new();
        [HideInInspector] public AttackState AttackState = new();
        #endregion

        [Header("Components")]
        [HideInInspector] public Animator Animator;
        public Transform Player;
        [HideInInspector] public NavMeshAgent Agent;
        [HideInInspector] public bool IsBloodDistroyed;

        [Header("Settings AI")]
        public Transform[] patrolpoints;
        [HideInInspector] int _currentpatrolpoints;
        public float IdleDuration = 2f;

        public float RangeDetection = 10f;
        public float AttackRange = 1.2f;
        public Transform LookAt;
        [HideInInspector] public float distanceToPlayer;
        //public Collider MinionCol;

        public AimStateManager aimManager;

        [SerializeField]CopBaton copBaton;

        public NavMeshObstacle NavObstacle;
        void Start()
        {
           Animator = GetComponent<Animator>();
           Agent = GetComponent<NavMeshAgent>();
           NavObstacle = GetComponent<NavMeshObstacle>();
            NavObstacle.enabled = false;
           CurrentState = IdleState;
           SwitchState(CurrentState);
           _currentpatrolpoints= 0;
        }

        void Update()
        {
            distanceToPlayer= Vector3.Distance(Player.position,transform.position);
            CurrentState.UpdateState(this);
        }

        public void SwitchState(BaseState newState)
        {
           
            CurrentState?.ExitState(this);
            CurrentState = newState;
            CurrentState.EnterState(this);
        }

        public void MoveToNextPatrolPoints()
        {
            //Verify if the patrol are not empty
            if (patrolpoints.Length == 0) return;
            Agent.destination = patrolpoints[_currentpatrolpoints].position;
            _currentpatrolpoints = (_currentpatrolpoints + 1) % patrolpoints.Length;
        }

       public bool IsPlayerInRange(float range)
       {
            return distanceToPlayer < range;
       }

       public void PlayerAttackedSound()
       {
            copBaton.PlayerAttackSound();
            aimManager.GetHitted();
           

       }

        public void DistroyBloodEffect()
        {
            aimManager.DistroyBlood();
            IsBloodDistroyed= true;
        }

        public void StartAttack()
        {
            copBaton.EnableDamage();
        }

        public void EndAttack()
        {
            copBaton.DisableDamage();
        }

      
    }

}
