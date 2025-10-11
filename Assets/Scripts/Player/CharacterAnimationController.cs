using UnityEngine;

public class CharacterAnimationController : MonoBehaviour
{
    [Header("🎭 Animation Components")]
    public Animator animator;                    // Karakter Animator'ı
    public TPSController tpsController;          // Hareket kontrolcüsü
    public PlayerShooting playerShooting;        // Ateş sistemi
    
    [Header("🏃 Movement Animation Settings")]
    public float walkSpeed = 2f;                 // Yürüme hızı eşiği
    public float runSpeed = 5f;                  // Koşma hızı eşiği
    public float animationSmoothTime = 0.1f;     // Animasyon geçiş yumuşaklığı
    
    [Header("🔫 Weapon Animation Settings")]
    public float aimTransitionSpeed = 5f;        // Nişan alma geçiş hızı
    public bool isAiming = false;                // Nişan alıyor mu?
    public bool isShooting = false;              // Ateş ediyor mu?
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    // Animation Parameters (Animator'daki parameter isimleri)
    private readonly string PARAM_SPEED = "Speed";
    private readonly string PARAM_IS_RUNNING = "IsRunning";
    private readonly string PARAM_IS_JUMPING = "IsJumping";
    private readonly string PARAM_IS_GROUNDED = "IsGrounded";
    private readonly string PARAM_IS_AIMING = "IsAiming";
    private readonly string PARAM_IS_SHOOTING = "IsShooting";
    private readonly string PARAM_SHOOT_TRIGGER = "ShootTrigger";
    
    // Private değişkenler
    private float currentSpeed = 0f;
    private bool wasGrounded = true;
    private bool wasAiming = false;
    private bool wasShooting = false;
    
    void Start()
    {
        InitializeComponents();
    }
    
    void InitializeComponents()
    {
        // Component'leri otomatik bul
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
            
        if (tpsController == null)
            tpsController = GetComponent<TPSController>();
            
        if (playerShooting == null)
            playerShooting = GetComponent<PlayerShooting>();
        
        // Null check
        if (animator == null)
        {
            Debug.LogError("❌ Animator bulunamadı! Karakter modeline Animator component'i ekleyin.");
            enabled = false;
            return;
        }
        
        if (showDebugInfo)
            Debug.Log("🎭 Character Animation Controller hazır!");
    }
    
    void Update()
    {
        if (animator == null) return;
        
        UpdateMovementAnimations();
        UpdateCombatAnimations();
        UpdateJumpAnimations();
    }
    
    void UpdateMovementAnimations()
    {
        // Hareket hızını hesapla
        Vector3 movement = tpsController.GetMovementVector();
        float targetSpeed = movement.magnitude;
        
        // Yumuşak geçiş ile hız güncellemesi
        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime / animationSmoothTime);
        
        // Hız parametresini güncelle
        animator.SetFloat(PARAM_SPEED, currentSpeed);
        
        // Koşma durumunu kontrol et
        bool isRunning = tpsController.IsRunning() && currentSpeed > walkSpeed;
        animator.SetBool(PARAM_IS_RUNNING, isRunning);
        
        // Debug bilgisi
        if (showDebugInfo && currentSpeed > 0.1f)
        {
            string moveState = isRunning ? "🏃 KOŞUYOR" : "🚶 YÜRÜYOR";
            Debug.Log($"{moveState} - Hız: {currentSpeed:F2}");
        }
    }
    
    void UpdateCombatAnimations()
    {
        // Nişan alma durumu
        isAiming = Input.GetMouseButton(1); // Sağ tık ile nişan al
        
        if (isAiming != wasAiming)
        {
            animator.SetBool(PARAM_IS_AIMING, isAiming);
            wasAiming = isAiming;
            
            if (showDebugInfo)
                Debug.Log(isAiming ? "🎯 NİŞAN ALIYOR" : "🎯 NİŞAN BIRAKTI");
        }
        
        // Ateş etme durumu
        isShooting = Input.GetMouseButton(0) && isAiming; // Sol tık + nişan = ateş
        
        if (isShooting != wasShooting)
        {
            animator.SetBool(PARAM_IS_SHOOTING, isShooting);
            wasShooting = isShooting;
        }
        
        // Ateş trigger'ı (tek seferlik ateş animasyonu için)
        if (Input.GetMouseButtonDown(0) && isAiming)
        {
            animator.SetTrigger(PARAM_SHOOT_TRIGGER);
            
            if (showDebugInfo)
                Debug.Log("🔫 ATEŞ ETTİ!");
        }
    }
    
    void UpdateJumpAnimations()
    {
        // Zeminde olma durumu
        bool isGrounded = tpsController.IsGrounded();
        
        if (isGrounded != wasGrounded)
        {
            animator.SetBool(PARAM_IS_GROUNDED, isGrounded);
            
            if (!isGrounded) // Zıplama başladı
            {
                animator.SetBool(PARAM_IS_JUMPING, true);
                if (showDebugInfo)
                    Debug.Log("⬆️ ZIPLADI!");
            }
            else // Yere indi
            {
                animator.SetBool(PARAM_IS_JUMPING, false);
                if (showDebugInfo)
                    Debug.Log("⬇️ YERE İNDİ!");
            }
            
            wasGrounded = isGrounded;
        }
    }
    
    // Public metodlar - diğer script'lerden kullanılabilir
    public void PlayCustomAnimation(string animationName)
    {
        if (animator.HasState(0, Animator.StringToHash(animationName)))
        {
            animator.Play(animationName);
            if (showDebugInfo)
                Debug.Log($"🎭 Özel animasyon oynatılıyor: {animationName}");
        }
    }
    
    public void SetAnimationSpeed(float speed)
    {
        animator.speed = speed;
    }
    
    public bool IsPlayingAnimation(string animationName)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(animationName);
    }
    
    // Debug için animator parametrelerini göster
    [ContextMenu("Show Animator Parameters")]
    public void ShowAnimatorParameters()
    {
        if (animator == null) return;
        
        Debug.Log("=== ANIMATOR PARAMETRELERİ ===");
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            string value = param.type switch
            {
                AnimatorControllerParameterType.Float => animator.GetFloat(param.name).ToString("F2"),
                AnimatorControllerParameterType.Int => animator.GetInteger(param.name).ToString(),
                AnimatorControllerParameterType.Bool => animator.GetBool(param.name).ToString(),
                AnimatorControllerParameterType.Trigger => "Trigger",
                _ => "Unknown"
            };
            Debug.Log($"📊 {param.name} ({param.type}): {value}");
        }
    }
}