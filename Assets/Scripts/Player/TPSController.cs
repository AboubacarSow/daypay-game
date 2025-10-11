// Bu dosya: Third Person Shooter kontrolü (Düzeltilmiş)
// Klasör: Scripts/Player/ - TPS hareket sistemi
using UnityEngine;

public class TPSController : MonoBehaviour
{
    [Header("🎮 Movement Settings")]
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float jumpForce = 10f;
    public float mouseSensitivity = 2f;
    public float runMouseSensitivity = 1f;   // Koşarken mouse hassasiyeti düşer
    
    [Header("🎯 Camera Settings")]
    public Transform cameraTarget;           // Kameranın bakacağı nokta
    public float cameraDistance = 6f;
    public float cameraHeight = 2f;
    public float mouseYSensitivity = 2f;     // Dikey mouse hassasiyeti (ayrı kontrol)
    public float cameraFollowSpeed = 5f;     // Kamera takip hızı
    public float minVerticalAngle = -30f;    // En alt bakış açısı
    public float maxVerticalAngle = 60f;     // En üst bakış açısı
    
    [Header("Components")]
    public CharacterController controller;
    public Camera playerCamera;
    public float rotationSpeed = 10f;    // smooth rotation speed when aligning to movement
    
    // Private değişkenler
    private Vector3 velocity;
    private bool isGrounded;
    private bool isRunning;
    private float currentSpeed;
    private float verticalRotation = 0f;     // Kamera dikey açısı
    
    // Input değişkenleri
    private Vector2 movementInput;
    private float horizontal;
    private float vertical;
    
    void Start()
    {
        InitializeComponents();
        SetupCamera();
        SetupInput();
        
        Debug.Log("🎮 TPS Controller hazır!");
    }
    
    void Update()
    {
        GetInput();
        // Handle camera first so movement direction uses the updated camera orientation
        HandleCamera();
        HandleMovement();
    }
    
    void InitializeComponents()
    {
        // Bileşenleri al
        controller = GetComponent<CharacterController>();
        playerCamera = Camera.main;
        
        // Null kontrolü
        if (controller == null)
        {
            Debug.LogError("❌ CharacterController bulunamadı!");
        }
    }
    
    void SetupCamera()
    {
        // Kamera target noktası oluştur
        if (cameraTarget == null)
        {
            GameObject targetObj = new GameObject("CameraTarget");
            targetObj.transform.SetParent(transform);
            targetObj.transform.localPosition = new Vector3(0, cameraHeight, 0);
            cameraTarget = targetObj.transform;
        }
    }
    
    void SetupInput()
    {
        // Mouse'u kilitle
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void GetInput()
    {
        // Hareket girişi (keyboard veya input handler'dan)
        if (movementInput == Vector2.zero)
        {
            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxis("Vertical");
        }
        else
        {
            horizontal = movementInput.x;
            vertical = movementInput.y;
        }
        
        // Koşma kontrolü
        isRunning = Input.GetKey(KeyCode.LeftShift);
        
        // Hız hesaplama
        currentSpeed = isRunning ? runSpeed : walkSpeed;
    }
    
    void HandleMovement()
    {
        // Yer kontrolü
        isGrounded = controller.isGrounded;
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
        
        // Hareket yönü hesaplama (kameraya göre)
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;
        
        // Y eksenini sıfırla (sadece yatay hareket)
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        // Hareket vektörü
        Vector3 moveDirection = forward * vertical + right * horizontal;
        
        // Karakteri hareket ettir
        if (moveDirection.magnitude > 0.1f)
        {
            // Smoothly rotate character's yaw toward movement direction.
            // Avoid instant snapping when moving strictly backward (vertical < 0) which can cause camera jitter.
            if (vertical > -0.1f)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDirection);
                Quaternion yawOnly = Quaternion.Euler(0f, targetRot.eulerAngles.y, 0f);
                transform.rotation = Quaternion.Slerp(transform.rotation, yawOnly, rotationSpeed * Time.deltaTime);
            }

            // Apply movement
            controller.Move(moveDirection * currentSpeed * Time.deltaTime);
        }
        
        // Zıplama
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * Physics.gravity.y);
            Debug.Log("🦘 Zıpladı!");
        }
        
        // Yerçekimi
        velocity.y += Physics.gravity.y * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    
    void HandleCamera()
    {
        // Koşarken mouse hassasiyetini azalt
        float currentMouseSensitivity = isRunning ? runMouseSensitivity : mouseSensitivity;
        float currentMouseYSensitivity = isRunning ? (mouseYSensitivity * 0.7f) : mouseYSensitivity;
        
        // Mouse girişi al
        float mouseX = Input.GetAxis("Mouse X") * currentMouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * currentMouseYSensitivity;
        
        // Player'ı yatay olarak döndür (sadece Y ekseni)
        transform.Rotate(Vector3.up * mouseX);
        
        // Dikey kamera açısını güncelle
        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, minVerticalAngle, maxVerticalAngle);
        
        // Kamera pozisyonunu hesapla
        Vector3 direction = new Vector3(0, 0, -cameraDistance);
        Quaternion rotation = Quaternion.Euler(verticalRotation, transform.eulerAngles.y, 0);
        Vector3 targetPosition = cameraTarget.position + rotation * direction;
        
        // Kamerayı yumuşak hareket ettir
        playerCamera.transform.position = Vector3.Lerp(
            playerCamera.transform.position, 
            targetPosition, 
            Time.deltaTime * cameraFollowSpeed
        );
        
        // Kamerayı target'a bakacak şekilde döndür
        playerCamera.transform.LookAt(cameraTarget.position);
    }
    
    // PUBLIC METHODS (FSM için)
    
    public bool IsMoving()
    {
        return Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f;
    }
    
    public bool IsRunning()
    {
        return isRunning && IsMoving();
    }
    
    public bool IsGrounded()
    {
        return isGrounded;
    }
    
    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }
    
    public Vector3 GetMoveDirection()
    {
        return new Vector3(horizontal, 0, vertical).normalized;
    }
    
    // ============= ANİMASYON SİSTEMİ İÇİN PUBLIC METODLAR =============
    
    public Vector3 GetMovementVector()
    {
        // Animasyon için hareket vektörü
        return new Vector3(horizontal, 0, vertical);
    }
    
    public Vector3 GetVelocity()
    {
        return velocity;
    }
    
    // ============= INPUT HANDLER İÇİN PUBLIC METODLAR =============
    
    public void SetMovementInput(Vector2 input)
    {
        movementInput = input;
    }
    
    public void SetRunning(bool running)
    {
        isRunning = running;
    }
    
    public void Jump()
    {
        if (isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * Physics.gravity.y);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // Kamera mesafesini görselleştir
        if (cameraTarget != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(cameraTarget.position, 0.5f);
            
            Gizmos.color = Color.red;
            Vector3 cameraPos = cameraTarget.position - transform.forward * cameraDistance;
            Gizmos.DrawWireSphere(cameraPos, 0.3f);
            Gizmos.DrawLine(cameraTarget.position, cameraPos);
        }
    }
}