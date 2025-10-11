using UnityEngine;

// Basit Player durumları - CharacterAnimationController ile birlikte çalışır
public class SimplePlayerState : MonoBehaviour
{
    public enum PlayerState
    {
        Idle,     // Durma
        Moving,   // Hareket (yürüme/koşma)
        Combat,   // Savaş (nişan/ateş)
        Dead      // Ölü
    }
    
    [Header("🎮 Player State")]
    public PlayerState currentState = PlayerState.Idle;
    
    [Header("Components")]
    private CharacterAnimationController animController;
    private TPSController tpsController;
    
    void Start()
    {
        animController = GetComponent<CharacterAnimationController>();
        tpsController = GetComponent<TPSController>();
    }
    
    void Update()
    {
        UpdateState();
    }
    
    void UpdateState()
    {
        PlayerState newState = DetermineState();
        
        if (newState != currentState)
        {
            currentState = newState;
            Debug.Log($"🎮 Player State: {currentState}");
        }
    }
    
    PlayerState DetermineState()
    {
        // Hareket kontrolü
        if (tpsController != null && tpsController.GetMovementVector().magnitude > 0.1f)
        {
            return PlayerState.Moving;
        }
        
        // Combat kontrolü
        if (animController != null && (animController.isAiming || animController.isShooting))
        {
            return PlayerState.Combat;
        }
        
        return PlayerState.Idle;
    }
    
    // Public getter
    public bool IsInCombat() => currentState == PlayerState.Combat;
    public bool IsMoving() => currentState == PlayerState.Moving;
    public bool IsIdle() => currentState == PlayerState.Idle;
}