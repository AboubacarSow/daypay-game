using Unity.Cinemachine;
using JetBrains.Annotations;
using StarterAssets;
using UnityEngine;
public class AimStateManager : MonoBehaviour
{

    //[SerializeField] Transform AimPosition;

    [HideInInspector] public AimBaseState CurrentState;
    
    [HideInInspector] public AimState AimState = new();
    [HideInInspector] public HipFireState HipState = new();
    [HideInInspector] public StarterAssetsInputs Input;
    [HideInInspector] public Animator Animator;
    public bool HasAnimator;

    public int AimID;
    //public int HipFireID;

    [SerializeField]LayerMask AimMask;

    [SerializeField] GameObject HealthMsg;


    [SerializeField][System.Obsolete] CinemachineVirtualCamera Camera;

    public float CurrentFOV;
    private readonly float FOVSmoothSpeed = 10f;
    public float HipFov;
    public float AdFOV=25f;


    [SerializeField] GameObject Crosshair;

    [SerializeField] GameObject bloodEffect;
    void Start()
    {
        Crosshair.SetActive(false);
        HipFov = Camera.m_Lens.FieldOfView;
        CurrentFOV = HipFov;
        Animator= GetComponent<Animator>();
        Input = GetComponent<StarterAssetsInputs>();
        HasAnimator = TryGetComponent(out Animator);
        AssignAnimationIDs();
        bloodEffect.SetActive(false);
        HealthMsg.SetActive(false);
        SwitchState(HipState);
    }

    [System.Obsolete]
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
            return;
        }

        Camera.m_Lens.FieldOfView = Mathf
                .Lerp(Camera.m_Lens.FieldOfView, CurrentFOV, FOVSmoothSpeed * Time.deltaTime);
        CurrentState.UpdateState(this);
        if (SaveScript.Health > 5)
        {
            HealthMsg.SetActive(false);
        }
    }

    

    public void SwitchState(AimBaseState state)
    {
        CurrentState?.ExitState(this);
        CurrentState = state;
        if(CurrentState==HipState)
            Crosshair.SetActive(false);
        else
            Crosshair.SetActive(true);
        CurrentState.EnterState(this);
    }


    private void AssignAnimationIDs()
    {
        AimID = Animator.StringToHash("Aiming");
    }

    public void GetHitted()
    {
        bloodEffect.SetActive(true);
        Animator.SetLayerWeight(3, 1);
        Animator.SetTrigger("isHitted");
        SaveScript.Health--;
        if(SaveScript.Health < 5)
        {
            HealthMsg.SetActive(true);
        }
        if (SaveScript.Health < 0) SaveScript.Health = 0;
    }
    public void DistroyBlood()
    {
        bloodEffect.SetActive(false);
    }
}

