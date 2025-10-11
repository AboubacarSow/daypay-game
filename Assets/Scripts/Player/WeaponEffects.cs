using UnityEngine;

/// <summary>
/// Silah efektleri sistemi - Muzzle flash, impact efektleri, sesler
/// </summary>
public class WeaponEffects : MonoBehaviour
{
    [Header("🔥 Muzzle Flash Efektleri")]
    public Transform muzzleFlashPoint;    // Namlu ucu noktası
    public GameObject muzzleFlashPrefab;  // Muzzle flash prefabı
    public Light muzzleFlashLight;        // Muzzle flash ışığı
    public float flashDuration = 0.1f;    // Flash süresi
    
    [Header("💥 Impact Efektleri")]
    public GameObject bulletImpactPrefab; // Mermi çarpma efekti
    public GameObject sparksPrefab;       // Kıvılcım efekti
    
    [Header("🔊 Ses Efektleri")]
    public AudioSource audioSource;      // Ses kaynağı
    public AudioClip fireSound;          // Ateş etme sesi
    public AudioClip reloadSound;        // Şarjör değiştirme sesi
    
    [Header("⚙️ Ayarlar")]
    public float impactEffectLifetime = 2f;
    
    private void Start()
    {
        // AudioSource yoksa oluştur
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = 0.5f;
        }
        
        // Muzzle flash light'ı başlangıçta kapat
        if (muzzleFlashLight != null)
        {
            muzzleFlashLight.enabled = false;
        }
    }
    
    /// <summary>
    /// Muzzle flash efektini oynat
    /// </summary>
    public void PlayMuzzleFlash()
    {
        // Basit light tabanlı muzzle flash
        if (muzzleFlashLight != null)
        {
            StartCoroutine(MuzzleFlashCoroutine());
        }
        
        // Muzzle flash prefabı varsa instantiate et
        if (muzzleFlashPrefab != null && muzzleFlashPoint != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, muzzleFlashPoint.position, muzzleFlashPoint.rotation);
            Destroy(flash, flashDuration);
        }
    }
    
    /// <summary>
    /// Impact efektini oluştur
    /// </summary>
    public void CreateImpactEffect(Vector3 hitPoint, Vector3 hitNormal)
    {
        // Basit kıvılcım efekti
        CreateSimpleSparkEffect(hitPoint, hitNormal);
        
        // Impact prefabı varsa kullan
        if (bulletImpactPrefab != null)
        {
            Quaternion rotation = Quaternion.LookRotation(hitNormal);
            GameObject impact = Instantiate(bulletImpactPrefab, hitPoint, rotation);
            Destroy(impact, impactEffectLifetime);
        }
    }
    
    /// <summary>
    /// Ateş etme sesini çal
    /// </summary>
    public void PlayFireSound()
    {
        if (audioSource != null && fireSound != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
    }
    
    /// <summary>
    /// Reload sesini çal
    /// </summary>
    public void PlayReloadSound()
    {
        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }
    }
    
    /// <summary>
    /// Muzzle flash light coroutine
    /// </summary>
    private System.Collections.IEnumerator MuzzleFlashCoroutine()
    {
        muzzleFlashLight.enabled = true;
        muzzleFlashLight.intensity = Random.Range(2f, 5f);
        muzzleFlashLight.color = Color.yellow;
        
        yield return new WaitForSeconds(flashDuration);
        
        muzzleFlashLight.enabled = false;
    }
    
    /// <summary>
    /// Basit kıvılcım efekti oluştur
    /// </summary>
    private void CreateSimpleSparkEffect(Vector3 position, Vector3 normal)
    {
        // Basit particle effect yoksa, küçük sarı küpler oluştur
        for (int i = 0; i < 3; i++)
        {
            GameObject spark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            spark.transform.position = position + Random.insideUnitSphere * 0.1f;
            spark.transform.localScale = Vector3.one * 0.02f;
            
            // Sarı renk ver
            Renderer renderer = spark.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.yellow;
            }
            
            // Fizik ekle
            Rigidbody rb = spark.AddComponent<Rigidbody>();
            rb.linearVelocity = (normal + Random.insideUnitSphere) * 3f;
            rb.angularVelocity = Random.insideUnitSphere * 10f;
            
            // 1 saniye sonra yok et
            Destroy(spark, 1f);
        }
    }
    
    /// <summary>
    /// Muzzle flash point'i otomatik oluştur
    /// </summary>
    [ContextMenu("Create Muzzle Flash Point")]
    public void CreateMuzzleFlashPoint()
    {
        if (muzzleFlashPoint == null)
        {
            GameObject flashPoint = new GameObject("MuzzleFlashPoint");
            flashPoint.transform.SetParent(transform);
            flashPoint.transform.localPosition = Vector3.forward * 0.5f; // Silahın önünde
            muzzleFlashPoint = flashPoint.transform;
            
            // Light component ekle
            Light light = flashPoint.AddComponent<Light>();
            light.type = LightType.Point;
            light.range = 5f;
            light.intensity = 3f;
            light.color = Color.yellow;
            light.enabled = false;
            
            muzzleFlashLight = light;
            
            Debug.Log("Muzzle Flash Point oluşturuldu!");
        }
    }
}