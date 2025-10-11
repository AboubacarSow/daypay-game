using UnityEngine;

public class TPSCamera : MonoBehaviour
{
    [Header("🎥 TPS Camera Settings")]
    public Transform target;                    // Takip edilecek obje (Player)
    public float distance = 5f;                 // Kameradan hedefe uzaklık
    public float height = 2f;                   // Kamera yüksekliği
    public float rotationSpeed = 2f;            // Fare ile döndürme hızı
    public float smoothSpeed = 10f;             // Kamera takip yumuşaklığı
    
    [Header("🔒 Constraints")]
    public float minVerticalAngle = -30f;       // En düşük bakış açısı
    public float maxVerticalAngle = 60f;        // En yüksek bakış açısı
    
    [Header("🎮 Input Settings")]
    public bool invertY = false;                // Y eksenini ters çevir
    public float mouseSensitivity = 2f;         // Fare hassasiyeti
    
    // Private değişkenler
    private float currentHorizontalAngle = 0f;
    private float currentVerticalAngle = 0f;
    private Vector3 currentPosition;
    
    void Start()
    {
        // Başlangıç pozisyonunu ayarla
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                target = player.transform;
        }
        
        // Cursor'u kilitle
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Başlangıç açılarını hesapla
        Vector3 angles = transform.eulerAngles;
        currentHorizontalAngle = angles.y;
        currentVerticalAngle = angles.x;
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        HandleInput();
        UpdateCameraPosition();
        UpdateCameraRotation();
    }
    
    void HandleInput()
    {
        // Fare input'unu al
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        // Y eksenini ters çevir (isteğe bağlı)
        if (invertY)
            mouseY = -mouseY;
        
        // Açıları güncelle
        currentHorizontalAngle += mouseX;
        currentVerticalAngle -= mouseY;
        
        // Dikey açıyı sınırla
        currentVerticalAngle = Mathf.Clamp(currentVerticalAngle, minVerticalAngle, maxVerticalAngle);
        
        // Escape tuşu ile cursor'u serbest bırak
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
    
    void UpdateCameraPosition()
    {
        // Kamera pozisyonunu hesapla
        Quaternion rotation = Quaternion.Euler(currentVerticalAngle, currentHorizontalAngle, 0);
        Vector3 offset = rotation * Vector3.back * distance;
        Vector3 targetPosition = target.position + Vector3.up * height + offset;
        
        // Yumuşak geçiş
        currentPosition = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
        transform.position = currentPosition;
    }
    
    void UpdateCameraRotation()
    {
        // Kamerayı hedefe doğru çevir
        Vector3 lookDirection = target.position + Vector3.up * height - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, smoothSpeed * Time.deltaTime);
    }
    
    // Public metodlar
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    
    public void SetDistance(float newDistance)
    {
        distance = newDistance;
    }
    
    // Kamerayı resetle
    [ContextMenu("Reset Camera")]
    public void ResetCamera()
    {
        if (target != null)
        {
            transform.position = target.position + Vector3.back * distance + Vector3.up * height;
            transform.LookAt(target.position + Vector3.up * height);
        }
    }
}