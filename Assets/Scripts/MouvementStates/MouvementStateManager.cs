using UnityEngine;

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
    #endregion

    #region Ground and Gravity
    [Header("Gravity and Groud")]
    [SerializeField] float groundYOffSet;
    [SerializeField] LayerMask groundMask;
    [SerializeField] float gravity = -9.81f;
    Vector3 velocity;
    Vector3 spherePosition;
    #endregion

    #region Controller
    CharacterController Controller;
    #endregion

    #region States
    MouvementBaseState CurrentState;
    public IdleState IdleState = new();
    public WalkState WalkState = new();
    public RunState RunState = new();
    public CrouchState CrouchState = new();
    #endregion

    [HideInInspector] public Animator Animator;
    void Start()
    {
        Controller=GetComponent<CharacterController>();
        Animator=GetComponentInChildren<Animator>();
        //The game starts at Idle State
        SwitchState(IdleState);
        Debug.Log("We hit the Idle state");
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

    bool IsGrounded()
    {
        spherePosition = new Vector3(transform.position.x, transform.position.y - groundYOffSet, transform.position.z);
        if (Physics.CheckSphere(spherePosition, Controller.radius - 0.05f, groundMask)) return true;
        return false;
    }
    void  Gravity()
    {
        if (!IsGrounded()) velocity.y += gravity * Time.deltaTime;
        else if (velocity.y < 0) velocity.y = -2;

        Controller.Move(velocity * Time.deltaTime);
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(spherePosition, Controller.radius - 0.05f);
    }
}
