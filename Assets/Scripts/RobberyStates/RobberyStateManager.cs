using StarterAssets;
using UnityEngine;
public class RobberyStateManager : MonoBehaviour
{
    [HideInInspector] public StarterAssetsInputs Input;
    [HideInInspector] public Animator Animator;

    [HideInInspector] public int RobId;
    [HideInInspector] public bool isRobbed=false;



    [HideInInspector] public RobberyBaseState CurrentState;

    [HideInInspector] public IdleRobberyState IdleState = new();
    [HideInInspector] public RobberyState RobberyState = new();

    void Start()
    {
        Animator = GetComponent<Animator>();
        Input = GetComponent<StarterAssetsInputs>();

        RobId = Animator.StringToHash("IsRobbing");

        SwichtState(IdleState);
    }

    // Update is called once per frame
    void Update()
    {
        CurrentState.UpdateState(this);
    }

    public void SwichtState(RobberyBaseState newState)
    {
        CurrentState?.ExitState(this);
        CurrentState = newState;    
        CurrentState.EnterState(this);  
    }



}
