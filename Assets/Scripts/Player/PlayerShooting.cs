// Bu dosya: Basit ateş etme sistemi
// Klasör: Scripts/Player/ - Ateş etme mekaniği
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("🔫 Weapon Settings")]
    public float fireRate = 0.1f;         // Ateş hızı (saniye)
    public float weaponRange = 50f;       // Silah menzili
    public int damage = 25;               // Hasar
    public LayerMask targetLayers = -1;   // Hangi layer'lara hasar verir
    
    [Header("🎯 Aiming")]
    public Transform firePoint;           // Mermi çıkış noktası
    public Camera playerCamera;           // Oyuncu kamerası
    
    [Header("🔫 Weapon System")]
    public WeaponHolder weaponHolder;     // Silah tutucu sistemi
    
    [Header("🎨 Effects")]
    public WeaponEffects weaponEffects;   // Silah efektleri
    public GameObject muzzleFlash;        // Namlu alevi efekti
    public GameObject impactEffect;       // Çarpma efekti
    public AudioSource gunAudio;         // Silah sesi
    public AudioClip fireSound;          // Ateş sesi
    
    [Header("Debug")]
    public bool showDebug = true;
    public bool showRaycast = true;
    
    private float nextFireTime = 0f;      // Bir sonraki ateş zamanı
    
    void Start()
    {
        playerCamera = Camera.main;
        weaponHolder = GetComponent<WeaponHolder>();
        
        // FirePoint'i WeaponHolder'dan al
        UpdateFirePoint();
        
        Debug.Log("🔫 Player Shooting sistemi hazır!");
    }
    
    void UpdateFirePoint()
    {
        // FirePoint'i silahtan al, yoksa varsayılan oluştur
        if (weaponHolder != null && weaponHolder.GetCurrentWeapon() != null)
        {
            Transform weaponFirePoint = weaponHolder.GetCurrentWeapon().transform.Find("FirePoint");
            if (weaponFirePoint != null)
            {
                firePoint = weaponFirePoint;
                return;
            }
        }
        
        // Varsayılan FirePoint oluştur
        if (firePoint == null)
        {
            GameObject firePointObj = new GameObject("FirePoint");
            firePointObj.transform.SetParent(transform);
            firePointObj.transform.localPosition = new Vector3(0.5f, 1.5f, 1f);
            firePoint = firePointObj.transform;
        }
    }
    
    void Update()
    {
        // Silah değiştiğinde FirePoint'i güncelle
        UpdateFirePoint();
        
        HandleShooting();
    }
    
    void HandleShooting()
    {
        // Sol tık ile ateş et
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    }
    
    void Fire()
    {
        // Kameradan raycast at
        Ray ray = playerCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;
        
        Vector3 targetPoint;
        
        // Raycast kontrolü
        if (Physics.Raycast(ray, out hit, weaponRange, targetLayers))
        {
            targetPoint = hit.point;
            
            // Hasar ver (eğer hedef NPCyse)
            var target = hit.collider.GetComponent<PoliceAI>();
            if (target != null)
            {
                target.TakeDamage(damage);
                if (showDebug) Debug.Log($"🎯 Hedefe hasar verildi: {hit.collider.name} - {damage} damage");
            }
            
            // Çarpma efekti
            CreateImpactEffect(hit.point, hit.normal);
        }
        else
        {
            // Hedef bulunamadı, maksimum menzile ateş et
            targetPoint = ray.origin + ray.direction * weaponRange;
        }
        
        // Visual ve ses efektleri
        CreateMuzzleFlash();
        PlayFireSound();
        
        // Debug ray
        if (showRaycast)
        {
            Debug.DrawRay(firePoint.position, (targetPoint - firePoint.position), Color.red, 0.5f);
        }
        
        if (showDebug) Debug.Log("🔫 Ateş edildi!");
    }
    
    void CreateMuzzleFlash()
    {
        // WeaponEffects kullan
        if (weaponEffects != null)
        {
            weaponEffects.PlayMuzzleFlash();
        }
        // Fallback - eski sistem
        else if (muzzleFlash != null && firePoint != null)
        {
            GameObject flash = Instantiate(muzzleFlash, firePoint.position, firePoint.rotation);
            Destroy(flash, 0.1f);
        }
    }
    
    void CreateImpactEffect(Vector3 position, Vector3 normal)
    {
        // WeaponEffects kullan  
        if (weaponEffects != null)
        {
            weaponEffects.CreateImpactEffect(position, normal);
        }
        // Fallback - eski sistem
        else if (impactEffect != null)
        {
            GameObject impact = Instantiate(impactEffect, position, Quaternion.LookRotation(normal));
            Destroy(impact, 2f); // 2 saniye sonra yok et
        }
    }
    
    void PlayFireSound()
    {
        // WeaponEffects kullan
        if (weaponEffects != null)
        {
            weaponEffects.PlayFireSound();
        }
        // Fallback - eski sistem  
        else if (gunAudio != null && fireSound != null)
        {
            gunAudio.PlayOneShot(fireSound);
        }
    }
    
    // PUBLIC METHODS
    
    public bool CanFire()
    {
        return Time.time >= nextFireTime;
    }
    
    public void SetFireRate(float newFireRate)
    {
        fireRate = newFireRate;
    }
    
    public void SetDamage(int newDamage)
    {
        damage = newDamage;
    }
    
    void OnDrawGizmosSelected()
    {
        // Silah menzilin görselleştir
        if (firePoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(firePoint.position, firePoint.forward * weaponRange);
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(firePoint.position, 0.1f);
        }
    }
}