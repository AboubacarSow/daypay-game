using Cinemachine;
using JetBrains.Annotations;
using StarterAssets;
using UnityEngine;
public class AimStateManager : MonoBehaviour
{

    //[SerializeField] Transform AimPosition;

    public AimBaseState CurrentState;
    
    public AimState AimState = new();
    public HipFireState HipState = new();
    public StarterAssetsInputs Input;
    [HideInInspector] public Animator Animator;
    public bool HasAnimator;

    public int AimID;
    //public int HipFireID;

    [SerializeField]LayerMask AimMask;


    [SerializeField] CinemachineVirtualCamera Camera;

    public float CurrentFOV;
    private float FOVSmoothSpeed = 10f;
    public float HipFov;
    public float AdFOV=30f;


    void Start()
    {
        HipFov = Camera.m_Lens.FieldOfView;
        CurrentFOV = HipFov;
        Animator= GetComponent<Animator>();
        Input = GetComponent<StarterAssetsInputs>();
        HasAnimator = TryGetComponent(out Animator);
        AssignAnimationIDs();

        SwitchState(HipState);
    }
    
    void Update()
    {
        if (Input.aim)
        {
            CurrentFOV = AdFOV;
        }
        else
        {
            CurrentFOV = HipFov;
        }
        if (Camera == null)
        {
            Debug.LogError("Main Camera not found!");
            return;
        }
        Debug.Log("[Main Camera found!]");

        Camera.m_Lens.FieldOfView = Mathf
                .Lerp(Camera.m_Lens.FieldOfView, CurrentFOV, FOVSmoothSpeed * Time.deltaTime);
        Debug.Log($"[Camera FOV value]: [{Camera.m_Lens.FieldOfView}]");
        Debug.Log($"[CurrentFOV]: [{CurrentFOV}]");
        Debug.Log($"[HipValue value]: [{HipFov}]"); 
        CurrentState.UpdateState(this);
    }

    

    public void SwitchState(AimBaseState state)
    {
        CurrentState?.ExitState(this);
        CurrentState = state;
        CurrentState.EnterState(this);
    }


    private void AssignAnimationIDs()
    {
        AimID = Animator.StringToHash("Aiming");
    }
}

