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

    void Start()
    {
        Animator= GetComponent<Animator>();
        Input = GetComponent<StarterAssetsInputs>();
        HasAnimator = TryGetComponent(out Animator);
        AssignAnimationIDs();

        SwitchState(HipState);
    }
    
    void Update()
    {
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

