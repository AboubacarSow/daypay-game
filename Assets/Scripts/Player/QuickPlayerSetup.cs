using UnityEngine;

public class QuickPlayerSetup : MonoBehaviour
{
    [Header("🚀 Hızlı Oyuncu Kurulumu")]
    [Space(10)]
    [Button("Setup Everything")]
    public bool setupButton;
    
    [Space(10)]
    [Header("🎮 Component Ekle")]
    [Button("Add TPS Controller")]
    public bool addTPS;
    
    [Button("Add Animation Controller")]
    public bool addAnimation;
    
    [Button("Add Player Shooting")]
    public bool addShooting;
    
    [Button("Add Animator")]
    public bool addAnimator;
    
    void Start()
    {
        // Otomatik setup
        SetupEverything();
    }
    
    [ContextMenu("🚀 Setup Everything")]
    public void SetupEverything()
    {
        Debug.Log("🚀 Hızlı kurulum başlıyor...");
        
        // 1. TPS Controller ekle
        if (GetComponent<TPSController>() == null)
        {
            gameObject.AddComponent<TPSController>();
            Debug.Log("✅ TPS Controller eklendi");
        }
        
        // 2. Character Animation Controller ekle
        if (GetComponent<CharacterAnimationController>() == null)
        {
            gameObject.AddComponent<CharacterAnimationController>();
            Debug.Log("✅ Character Animation Controller eklendi");
        }
        
        // 3. Simple Player State ekle
        if (GetComponent<SimplePlayerState>() == null)
        {
            gameObject.AddComponent<SimplePlayerState>();
            Debug.Log("✅ Simple Player State eklendi");
        }
        
        // 4. Player Shooting ekle
        if (GetComponent<PlayerShooting>() == null)
        {
            gameObject.AddComponent<PlayerShooting>();
            Debug.Log("✅ Player Shooting eklendi");
        }
        
        // 5. Weapon Holder ekle
        if (GetComponent<WeaponHolder>() == null)
        {
            gameObject.AddComponent<WeaponHolder>();
            Debug.Log("✅ Weapon Holder eklendi");
        }
        
        // 6. Player Input Handler ekle
        if (GetComponent<PlayerInputHandler>() == null)
        {
            gameObject.AddComponent<PlayerInputHandler>();
            Debug.Log("✅ Player Input Handler eklendi");
        }
        
        // 7. TPS Camera setup (main camera'yı ayarla)
        Camera mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<TPSCamera>() == null)
        {
            mainCam.gameObject.AddComponent<TPSCamera>();
            var tpsCamera = mainCam.GetComponent<TPSCamera>();
            tpsCamera.target = transform;
            Debug.Log("✅ TPS Camera eklendi");
        }
        
        // 8. Animator ekle (çocuk objelerde yoksa)
        Animator anim = GetComponentInChildren<Animator>();
        if (anim == null)
        {
            gameObject.AddComponent<Animator>();
            Debug.Log("✅ Animator eklendi");
        }
        
        Debug.Log("🎉 Kurulum tamamlandı!");
    }
}

// Button attribute for inspector
public class ButtonAttribute : PropertyAttribute
{
    public string MethodName { get; }
    
    public ButtonAttribute(string methodName)
    {
        MethodName = methodName;
    }
}