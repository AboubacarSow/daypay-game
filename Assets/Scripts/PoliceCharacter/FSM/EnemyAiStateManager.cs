using PoliceCharacter.FSM.States;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace PoliceCharacter.FSM
{
    public class EnemyAiStateManager : MonoBehaviour
    {
        #region States
        [Header("Mouvemens States")]
        [HideInInspector] public BaseState CurrentState;
        [HideInInspector] public BaseState PreviousState;
        [HideInInspector] public States.IdleState IdleState = new();
        [HideInInspector] public PatrolState PatrolState = new();
        [HideInInspector] public ChaseState ChaseState = new();
        [HideInInspector] public AttackState AttackState = new();
        [HideInInspector] public OnShootState OnShootState = new();
        [HideInInspector] public DeathState DeathState = new();

        [HideInInspector] public int IsDeathID;
        private bool isDeath=false;
        #endregion
        #region Ground and Gravity
        [Header("Gravity and Groud")]
        [SerializeField] float groundYOffSet;
        [SerializeField] LayerMask groundMask;
        [SerializeField] float gravity = -9.81f;
        Vector3 velocity;
        #endregion


        [Header("Components")]
        [HideInInspector] public Animator Animator;
        public Transform Player;
        [HideInInspector] public NavMeshAgent Agent;
        [HideInInspector] public bool IsBloodDistroyed;
        private CharacterController controller;
        public float snapDownDistance = 5f;     
        public float snapSpeed = 5f;            
        public float settleDelay = 0.1f;
        public bool deathHandled = false;
        [SerializeField] AudioClip _deathsound;
        AudioSource _deathaudio;

        [Header("Settings AI")]
        public Transform[] patrolpoints;
        [HideInInspector] int _currentpatrolpoints;
        public float IdleDuration = 1f;
        public float RangeDetection = 10f;
        public float AttackRange = 1.2f;
        public Transform LookAt;
        [HideInInspector] public float distanceToPlayer;
        public Collider MinionCol;
        public AimStateManager aimManager;
        [SerializeField]CopBaton copBaton;
        public NavMeshObstacle NavObstacle;
        void Start()
        {
           Animator = GetComponent<Animator>();
           Agent = GetComponent<NavMeshAgent>();
           NavObstacle = GetComponent<NavMeshObstacle>();
           controller= GetComponent<CharacterController>();
            _deathaudio= GetComponent<AudioSource>();
            NavObstacle.enabled = false;
           CurrentState = IdleState;
           SwitchState(CurrentState);
           _currentpatrolpoints= 0;
            IsDeathID = Animator.StringToHash("isDeath");
            isDeath = Animator.GetBool(IsDeathID);
        }

        void Update()
        {
            if (!isDeath)
            {
                distanceToPlayer= Vector3.Distance(Player.position,transform.position);
                CurrentState.UpdateState(this);
            }
            else if(isDeath && !deathHandled)
            {
                StartCoroutine(HandleDeathCoroutine());
                deathHandled = true;
            }
        }
      

        public IEnumerator HandleDeathCoroutine()
        {
            if (Agent != null) Agent.enabled = false;
            controller.enabled = true;

            yield return new WaitForSeconds(settleDelay);

            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, snapDownDistance))
            {
                float distanceToGround = transform.position.y - hit.point.y;

                if (distanceToGround > 0.05f)
                {
                    float elapsed = 0f;
                    float duration = Mathf.Clamp(distanceToGround / snapSpeed, 0.05f, 0.5f);

                    Vector3 startPos = transform.position;
                    Vector3 targetPos = new(startPos.x, hit.point.y, startPos.z);

                    while (elapsed < duration)
                    {
                        elapsed += Time.deltaTime;
                        float t = elapsed / duration;
                        transform.position = Vector3.Lerp(startPos, targetPos, t);
                        yield return null;
                    }

                    transform.position = targetPos;
                }
            }
            controller.enabled = false;
        }
        public void HandleGravity()
        {
        
            if (!IsGrounded()) velocity.y += gravity * Time.deltaTime;
            else if (velocity.y < 0) velocity.y = -2;

            controller.Move(velocity * Time.deltaTime);
        }

        public void SwitchState(BaseState newState)
        {
            if(CurrentState!=OnShootState)
                PreviousState=CurrentState;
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

        bool IsGrounded()
        {
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundYOffSet, transform.position.z);
            if (Physics.CheckSphere(spherePosition, controller.radius - 0.05f, groundMask)) return true;
            return false;
        }

        public void DeathSound()
        {
            _deathaudio.clip = _deathsound;
            _deathaudio.Play();
        }
        public void DestroyEnemy(float latence)
        {
            GameObject.Destroy(gameObject,latence);
        }
    }

}
