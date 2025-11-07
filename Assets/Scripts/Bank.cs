using System.Collections;
using UnityEngine;
using TMPro; // veya UnityEngine.UI.Text

public class Bank : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private TextMeshProUGUI _promptText; // UI text (opsiyonel)

    [Header("Config")]
    [SerializeField] private float _triggerRadius = 2f;
    [SerializeField] private float _robberyDuration = 5f;
    [SerializeField] private string _robberyAnimParam = "Robbery";
    [SerializeField] private bool _forceShowPromptForTest = false;
    [SerializeField] private string _requiredTag = "RobberyZone"; // sadece bu tag'li objeler tetikleyecek

    [Header("Hold to Rob")]
    [SerializeField] private float _holdDuration = 2f; // E'ye basılı tutma süresi (saniye)
    private float _holdTimer = 0f;

    private SpinnerPlayer _player;
    private bool _isRobbing;
    private bool _canRob;

    void Start()
    {
        _player = FindFirstObjectByType<SpinnerPlayer>();
        if (_player == null)
        {
            Debug.LogError("[Bank] Player bulunamadı! Sahnede Player script'li obje olmalı.");
        }
        else
        {
            Debug.Log($"[Bank] Player bulundu: {_player.name} @ {_player.transform.position}");
        }
        
        if (_promptText != null) 
        {
            _promptText.gameObject.SetActive(false);
            Debug.Log("[Bank] Prompt text bulundu ve gizlendi.");
        }
        else
        {
            Debug.LogWarning("[Bank] Prompt text atanmamış!");
        }

        if (_gameManager == null)
        {
            Debug.LogError("[Bank] GameManager referansı atanmamış!");
        }
        else
        {
            Debug.Log("[Bank] GameManager bulundu.");
        }

        // BANK POZİSYONUNU LOGLA
        Debug.Log($"[Bank] Bank pozisyonu (world): {transform.position}");
        Debug.Log($"[Bank] Bank pozisyonu (local): {transform.localPosition}");
        
        // TEST: prompt'un kendisi görünür mü kontrolü
        if (_promptText != null && _forceShowPromptForTest)
        {
            _promptText.text = "E'ye basınız (TEST)";
            _promptText.gameObject.SetActive(true);
            Debug.Log("[Bank TEST] Prompt zorla gösterildi.");
        }

        // Trigger collider kontrolü
        var col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError("[Bank] Bu objede Collider yok! Box/Sphere Collider ekleyin ve isTrigger=true yapın.");
        }
        else if (!col.isTrigger)
        {
            Debug.LogWarning("[Bank] Collider isTrigger=false! Trigger event çalışmaz, isTrigger=true yapın.");
        }
        else
        {
            Debug.Log($"[Bank] Trigger collider bulundu: {col.GetType().Name}");
        }

        // Tag kontrolü (opsiyonel ama önerilen)
        if (!string.IsNullOrEmpty(_requiredTag) && !gameObject.CompareTag(_requiredTag))
        {
            Debug.LogWarning($"[Bank] Bu objenin tag'i '{gameObject.tag}' ama gerekli tag '{_requiredTag}'. Script devre dışı bırakılıyor.");
            enabled = false; // bu Bank script'ini devre dışı bırak
        }
    }

    void Update()
    {
        if (_player == null || _gameManager == null) return;
        if (_gameManager.IsBankRobbed) return;
        if (_isRobbing) return;

        // artık mesafe hesaplaması yok; trigger event'leri _canRob'u yönetiyor

        if (_promptText != null)
        {
            if (_canRob)
            {
                _promptText.gameObject.SetActive(true);

                if (Input.GetKey(KeyCode.E))
                {
                    _holdTimer += Time.deltaTime;
                    float pct = Mathf.Clamp01(_holdTimer / _holdDuration);
                    int percent = Mathf.RoundToInt(pct * 100f);
                    _promptText.text = $"E'ye basılı tutun: {percent}%";

                    if (_holdTimer >= _holdDuration && !_isRobbing)
                    {
                        StartCoroutine(RobberyRoutine());
                        _holdTimer = 0f;
                    }
                }
                else
                {
                    _holdTimer = 0f;
                    _promptText.text = "E'ye basınız";
                }
            }
            else
            {
                _holdTimer = 0f;
                _promptText.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator RobberyRoutine()
    {
        _isRobbing = true;

        // UI text değiştir
        if (_promptText != null)
            _promptText.text = "Soygun yapılıyor...";

        // Player hareketi durdur (opsiyonel: CharacterController/NavMeshAgent disable)
        var cc = _player.GetComponent<CharacterController>();
        var agent = _player.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (cc != null) cc.enabled = false;
        if (agent != null) agent.enabled = false;

        // Animasyon başlat (Animator'da trigger kullan)
        var anim = _player.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            // Trigger kullan:
            anim.SetTrigger(_robberyAnimParam);
        }

        // animasyon süresince bekle
        yield return new WaitForSeconds(_robberyDuration);

        // Hareketi geri aç
        if (cc != null) cc.enabled = true;
        if (agent != null) agent.enabled = true;

        // Soygun tamamlandı
        _gameManager.IsBankRobbed = true;
        _gameManager.EnablePortal();

        if (_promptText != null)
        {
            _promptText.text = "Soygun başarılı! Kırmızı noktaya ilerleyip haritayı tamamlayın.";
            yield return new WaitForSeconds(3f);
            _promptText.gameObject.SetActive(false);
        }

        _isRobbing = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _triggerRadius);
    }

    void OnDrawGizmos()
    {
        // Trigger radius'u sarı tel küre olarak göster
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _triggerRadius);
        
        // Bank'in pozisyonunu yeşil küp olarak göster
        Gizmos.color = Color.green;
        Gizmos.DrawCube(transform.position, Vector3.one * 0.5f);
    }

    // Yeni: trigger eventleri ile _canRob yönetimi (daha fazla debug)
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Bank] OnTriggerEnter çağrıldı: {other.gameObject.name}");
        
        if (other.TryGetComponent<SpinnerPlayer>(out _))
        {
            _canRob = true;
            Debug.Log("[Bank] Player trigger'a girdi - _canRob = true");
            
            if (_promptText != null)
            {
                _promptText.gameObject.SetActive(true);
                _promptText.text = "E'ye basınız";
                Debug.Log("[Bank] Prompt text aktif edildi.");
            }
            else
            {
                Debug.LogError("[Bank] _promptText NULL!");
            }
        }
        else if (other.CompareTag("Player"))
        {
            // Alternatif: SpinnerPlayer component yoksa tag ile kontrol
            _canRob = true;
            Debug.Log("[Bank] Player (tag ile) trigger'a girdi - _canRob = true");
            
            if (_promptText != null)
            {
                _promptText.gameObject.SetActive(true);
                _promptText.text = "E'ye basınız";
            }
        }
        else
        {
            Debug.LogWarning($"[Bank] Trigger'a giren obje Player değil: {other.gameObject.name}");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"[Bank] OnTriggerExit çağrıldı: {other.gameObject.name}");
        
        if (other.TryGetComponent<SpinnerPlayer>(out _) || other.CompareTag("Player"))
        {
            _canRob = false;
            _holdTimer = 0f;
            Debug.Log("[Bank] Player trigger'dan çıktı - _canRob = false");
            
            if (_promptText != null)
            {
                _promptText.gameObject.SetActive(false);
            }
        }
    }
}
