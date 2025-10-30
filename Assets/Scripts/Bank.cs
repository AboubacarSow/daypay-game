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
    [SerializeField] private string _robberyAnimParam = "Robbery"; // boşlukları kaldırdım — "   " YANLIŞ!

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
    }

    void Update()
    {
        if (_player == null)
        {
            Debug.LogError("[Bank] Player null!");
            return;
        }

        if (_gameManager == null)
        {
            Debug.LogError("[Bank] GameManager null!");
            return;
        }

        if (_gameManager.IsBankRobbed) return;
        if (_isRobbing) return;

        Vector3 bankPos = transform.position;
        Vector3 playerPos = _player.transform.position;
        float dist = Vector3.Distance(bankPos, playerPos);
        _canRob = dist <= _triggerRadius;

        // POZISYONLARI LOGLA
        Debug.Log($"[Bank] Bank: {bankPos} | Player: {playerPos} | Mesafe: {dist:F2} / Trigger: {_triggerRadius} / CanRob: {_canRob}");

        // UI göster/gizle
        if (_promptText != null)
        {
            _promptText.gameObject.SetActive(_canRob);
            if (_canRob)
            {
                Debug.Log("[Bank] UI aktif edildi!");
            }
        }
        else
        {
            Debug.LogWarning("[Bank] _promptText NULL!");
        }

        // E tuşu
        if (_canRob && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("[Bank] E tuşuna basıldı, soygun başlıyor!");
            StartCoroutine(RobberyRoutine());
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

        // Animasyon başlat (Animator'da bool veya trigger kullan)
        var anim = _player.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            // Bool kullanıyorsan:
            anim.SetBool(_robberyAnimParam, true);
            // Trigger kullanıyorsan: anim.SetTrigger(_robberyAnimParam);
        }

        yield return new WaitForSeconds(_robberyDuration);

        // Animasyon bitir
        if (anim != null) anim.SetBool(_robberyAnimParam, false);

        // Hareketi geri aç
        if (cc != null) cc.enabled = true;
        if (agent != null) agent.enabled = true;

        // Soygun tamamlandı
        _gameManager.IsBankRobbed = true;
        _gameManager.EnablePortal();

        if (_promptText != null)
        {
            _promptText.text = "Soygun başarılı! Portala git.";
            yield return new WaitForSeconds(2f);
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
}
