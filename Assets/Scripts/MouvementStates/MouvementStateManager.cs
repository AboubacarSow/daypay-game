using UnityEngine;
using UnityEngine.InputSystem.XR;

public class MouvementStateManager : MonoBehaviour
{

    #region Mouvement
    [Header("Movement Settings")]
    public float horizontalInput, verticalInput;
    [HideInInspector] public Vector3 direction;
    #endregion

    #region Mouvement Speeds
    public float currentSpeed;
    public float walkSpeed = 3, walkBackSpeed = 2;
    public float runSpeed = 7, runBackSpeed = 5;
    public float crouchSpeed = 2, crouchBackSpeed = 1;

    public float CrossFadeDuration = 0.1f;
    #endregion

    #region Mouvement Params
    [HideInInspector] public string Walking = "Walking";
    [HideInInspector]public string Running = "Running";
    [HideInInspector]public string Crouching = "Crouching";
    [HideInInspector]public string Idle = "Idle";
    [HideInInspector]public string Jump = "Jump";
    [HideInInspector]public string Grounded = "Grounded";
    [HideInInspector] public string FreeFall = "FreeFall";
    #endregion

    #region Ground and Gravity
    [Header("PlayerGravity and Groud")]
    [SerializeField] float groundYOffSet;
    [SerializeField] LayerMask groundMask;
    public float PlayerGravity = -10f;
    public Vector3 Velocity;
    Vector3 spherePosition;

    public float JumpForce = 10f;
    [HideInInspector] public string JUMP_SPEED_PARAMS = "JLSpeed";
    #endregion

    #region Controller
    CharacterController Controller;
    #endregion

    #region States
    MouvementBaseState CurrentState;
    public MouvementBaseState PreviousState;
    public IdleState IdleState = new();
    public WalkState WalkState = new();
    public RunState RunState = new();
    public CrouchState CrouchState = new();

    public InAirState InAirState = new();
    public FreeFallState FreeFallState = new();  
    public JumpState JumpStartState = new();
    #endregion


    #region Audio Settings
    public AudioClip[] FootstepAudioClips;
    [Range(0, 1)] public float FootstepAudioVolume = 0.5f;
    #endregion
    [SerializeField] Transform StartPoint;
    [HideInInspector] public Animator Animator;
    void Start()
    {
        Controller=GetComponent<CharacterController>();
        Controller.transform.position=StartPoint.position;
        Animator=GetComponentInChildren<Animator>();
        //The game starts at Idle State
        SwitchState(IdleState);
    }

    void Update()
    {
        GetDirectionAndMove();
        Gravity();
        Animator.SetFloat("HorInput", horizontalInput);
        Animator.SetFloat("VerInput", verticalInput);
        CurrentState.UpdateState(this);
    }

    public void SwitchState(MouvementBaseState state)
    {
        PreviousState = CurrentState;
        CurrentState?.ExitState(this);
        CurrentState = state;
        CurrentState.EnterState(this);
    }
    public void HandleMouvementState()
    {
        if (direction.magnitude > 0.1f)
        {
            //Clicking on LeftShift enable Run
            if (Input.GetKey(KeyCode.LeftShift)) SwitchState(RunState);
            else SwitchState(WalkState);

            return;
        }
        if (direction.magnitude < 0.1f)
        {
            SwitchState(IdleState);
            return;
        }
        //Clicking on C enable Crouch
        if (Input.GetKey(KeyCode.C))
        {
            SwitchState(CrouchState);
            return;
        }
    }

    private void GetDirectionAndMove()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        direction=transform.forward*verticalInput+ transform.right*horizontalInput;
        Controller.Move(currentSpeed * Time.deltaTime * direction.normalized);

    }

    private void Move(Vector3 direction)
    {
        Controller.Move(currentSpeed*Time.deltaTime * direction.normalized);
    }

    public bool IsGrounded()
    {
        spherePosition = new Vector3(transform.position.x, transform.position.y - groundYOffSet, transform.position.z);
        return (Physics.CheckSphere(spherePosition, Controller.radius - 0.05f, groundMask));
   
    }
    void  Gravity()
    {
        if (!IsGrounded()) Velocity.y += PlayerGravity * Time.deltaTime;
        else if (Velocity.y < 0) Velocity.y = -2;

        Controller.Move(Velocity * Time.deltaTime);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(spherePosition, Controller.radius - 0.05f);
    }

    private void OnFootstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight > 0.5f)
        {
            if (FootstepAudioClips.Length > 0)
            {
                var index = Random.Range(0, FootstepAudioClips.Length);
                AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(Controller.center), FootstepAudioVolume);
            }
        }
    }
}
