using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [Header("🎮 Input Settings")]
    public bool enableInput = true;
    
    [Header("🎯 Input Events")]
    public UnityEngine.Events.UnityEvent<Vector2> OnMovementInput;
    public UnityEngine.Events.UnityEvent<bool> OnRunInput;
    public UnityEngine.Events.UnityEvent OnJumpInput;
    public UnityEngine.Events.UnityEvent<bool> OnAimInput;
    public UnityEngine.Events.UnityEvent OnShootInput;
    public UnityEngine.Events.UnityEvent OnReloadInput;
    
    // Input değerleri
    private Vector2 movementInput;
    private bool isRunning;
    private bool isAiming;
    
    // Component referansları
    private TPSController tpsController;
    private CharacterAnimationController animationController;
    private PlayerShooting playerShooting;
    
    void Start()
    {
        // Component'leri bul
        tpsController = GetComponent<TPSController>();
        animationController = GetComponent<CharacterAnimationController>();
        playerShooting = GetComponent<PlayerShooting>();
    }
    
    void Update()
    {
        if (!enableInput) return;
        
        HandleKeyboardInput();
        SendInputToComponents();
    }
    
    void HandleKeyboardInput()
    {
        // WASD Hareket
        movementInput.x = Input.GetAxisRaw("Horizontal");
        movementInput.y = Input.GetAxisRaw("Vertical");
        
        // Koşma (Shift)
        isRunning = Input.GetKey(KeyCode.LeftShift);
        
        // Zıplama (Space)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnJumpInput?.Invoke();
        }
        
        // Nişan alma (Sağ fare tuşu)
        isAiming = Input.GetMouseButton(1);
        
        // Ateş etme (Sol fare tuşu)
        if (Input.GetMouseButtonDown(0))
        {
            OnShootInput?.Invoke();
        }
        
        // Reload (R tuşu)
        if (Input.GetKeyDown(KeyCode.R))
        {
            OnReloadInput?.Invoke();
        }
    }
    
    void SendInputToComponents()
    {
        // Movement Input
        OnMovementInput?.Invoke(movementInput);
        
        // Run Input
        OnRunInput?.Invoke(isRunning);
        
        // Aim Input
        OnAimInput?.Invoke(isAiming);
        
        // Component'lere direct gönder
        if (tpsController != null)
        {
            tpsController.SetMovementInput(movementInput);
            tpsController.SetRunning(isRunning);
        }
        
        if (animationController != null)
        {
            animationController.isAiming = isAiming;
        }
    }
    
    // Input System ile kullanım için
    public void OnMove(InputAction.CallbackContext context)
    {
        if (!enableInput) return;
        movementInput = context.ReadValue<Vector2>();
    }
    
    public void OnRun(InputAction.CallbackContext context)
    {
        if (!enableInput) return;
        isRunning = context.ReadValueAsButton();
    }
    
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!enableInput) return;
        if (context.performed)
            OnJumpInput?.Invoke();
    }
    
    public void OnAim(InputAction.CallbackContext context)
    {
        if (!enableInput) return;
        isAiming = context.ReadValueAsButton();
    }
    
    public void OnShoot(InputAction.CallbackContext context)
    {
        if (!enableInput) return;
        if (context.performed)
            OnShootInput?.Invoke();
    }
    
    public void OnReload(InputAction.CallbackContext context)
    {
        if (!enableInput) return;
        if (context.performed)
            OnReloadInput?.Invoke();
    }
    
    // Debug
    public Vector2 GetMovementInput() => movementInput;
    public bool IsRunning() => isRunning;
    public bool IsAiming() => isAiming;
}