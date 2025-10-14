using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// GameManager: Sahne geçişleri, oyuncu başlangıcı ve oyun akışını yönetir.
// Projede tek bir GameManager olmalı (singleton gibi davranır, DontDestroyOnLoad ile sahneler arası kalıcıdır).
public class GameManager : MonoBehaviour
{
    // Player referansı (sahnede bulunur)
    private GameObject _player;
    // Oyuncunun başlatılacağı nokta (sahnede 'PlayerStart' isimli obje olmalı)
    private GameObject _playerStart;

    // Banka soygunu tamamlandı mı? (oyun akışı için kullanılabilir)
    public bool IsBankRobbed { get; set; }

    private void Awake()
    {
        // GameManager sahneler arası kaybolmasın
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        // Oyun başladığında ek işlemler buraya eklenebilir
    }

    // Sahne yükleme fonksiyonu
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Portal tetiklendiğinde sahne geçişi
    public void PortalEntered()
    {
        string current = SceneManager.GetActiveScene().name;
        
        // Level 1'den Level 2'ye geçiş
        if (current == SceneNames.Level1)
        {
            LoadScene(SceneNames.Level2);
            return;
        }
        
        // Level 2'den Level 3'e geçiş
        if (current == SceneNames.Level2)
        {
            LoadScene(SceneNames.Level3);
            return;
        }
        
        // Level 3'ten Ana Menüye geri dönüş (oyun bitişi)
        if (current == SceneNames.Level3)
        {
            if (_player != null) Destroy(_player);
            Destroy(gameObject);
            LoadScene(SceneNames.MainMenu);
            return;
        }
    }

    // Sahne yüklendiğinde çağrılır
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Level 1 yüklendiğinde
        if (scene.name == SceneNames.Level1)
        {
            _player = GameObject.FindWithTag("Player");
            if (_player == null) throw new Exception("Player not found in scene!");
            ToPlayerStart();
        }
        
        // Level 2 yüklendiğinde
        if (scene.name == SceneNames.Level2)
        {
            ToPlayerStart();
            EnablePortal();
        }
        
        // Level 3 yüklendiğinde
        if (scene.name == SceneNames.Level3)
        {
            ToPlayerStart();
            EnablePortal();
        }
        
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Portalı aktif et (ör: kasadan çıkış)
    public void EnablePortal()
    {
        // Portal objesini bul (inactive objeler dahil)
        GameObject teleport = GameObject.Find("Teleport");
        if (teleport != null)
        {
            teleport.transform.parent.gameObject.SetActive(true);
        }
    }

    // Oyuncuyu başlangıç noktasına taşı
    private void ToPlayerStart()
    {
        _playerStart = GameObject.Find("PlayerStart");
        
        if (_playerStart != null && _player != null)
        {
            // Player.cs'deki SetPosition kullan
            Player playerScript = _player.GetComponent<Player>();
            if (playerScript != null)
            {
                playerScript.SetPosition(_playerStart.transform.position);
            }
            else
            {
                _player.transform.position = _playerStart.transform.position;
            }
        }
    }

    // Ana menüde "Start" butonuna basınca çağrılır
    public void StartGame()
    {
        LoadScene(SceneNames.Level1); // İlk level'i başlat
    }

    // Ana menüde "Quit" butonuna basınca çağrılır
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

/*
Açıklamalar (3 Level için güncellenmiş):
- Level 1 → Level 2 → Level 3 → Ana Menü akışı tanımlandı
- Her level için oyuncu başlangıç pozisyonu ayarlanır
- Level 2 ve Level 3'te portal otomatik aktif edilir
- Level 3 bittiğinde oyun tamamlanır ve ana menüye döner
- SceneNames.cs ile sahne isimleri string hatalarından korunur
*/
