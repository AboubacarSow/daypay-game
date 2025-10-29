using System;
using NUnit.Framework;
using Pdays.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections; // ADDED

public class GameManager : MonoBehaviour
{
    private Player _player;
    private GameObject _playerStart;

    private bool _isBankRobbed;

    public bool IsBankRobbed
    {
        get => _isBankRobbed;
        set => _isBankRobbed = value;
    }

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
    }

    public void LoadScene(string sceneName)
    {
        // Önce abone ol, sonra yükle (event kaçmasın)
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(sceneName);
    }

    public void PortalEntered()
    {
        if (SceneManager.GetActiveScene().name == "Level1")
        {
            LoadScene("Level2");
            return;
        }        
        
        if (SceneManager.GetActiveScene().name == nameof(SceneName.Level_2))
        {
            Destroy(_player.gameObject);
            Destroy(gameObject);
            
            LoadScene(nameof(SceneName.MainMenu));

            return;
        }
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (_player == null)
            _player = FindFirstObjectByType<Player>();

        // Sahne objeleri yerleşsin diye coroutine ile spawn yap
        StartCoroutine(PlacePlayerStartRoutine());

        // Tek seferlik
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void ToPlayerStart()
    {
        if (_player == null)
            _player = FindFirstObjectByType<Player>();
        if (_player == null) return;

        // 1) Önce sahneye özel ad: "<SceneName>_PlayerStart" (örn: "Level2_PlayerStart")
        var scene = SceneManager.GetActiveScene();
        string sceneSpecific = scene.name + "_PlayerStart";
        GameObject chosen = GameObject.Find(sceneSpecific);

        // 2) Yoksa o sahnedeki tüm "PlayerStart" adaylarını topla (sadece aktif sahnede)
        if (chosen == null)
        {
            var all = Resources.FindObjectsOfTypeAll<Transform>()
                .Where(t =>
                    t.gameObject.activeInHierarchy &&
                    t.gameObject.scene == scene &&
                    t.name == "PlayerStart")
                .Select(t => t.gameObject)
                .ToList();

            if (all.Count == 1)
            {
                chosen = all[0];
            }
            else if (all.Count > 1)
            {
                // Deterministik seçim: tam hiyerarşi yoluna göre sırala ve ilkini seç
                chosen = all
                    .OrderBy(go => GetHierarchyPath(go.transform))
                    .First();

                Debug.LogWarning(
                    "[GameManager] Birden fazla 'PlayerStart' bulundu. Deterministik seçim yapıldı:\n" +
                    string.Join("\n", all.Select(go => "- " + GetHierarchyPath(go.transform))) +
                    $"\nSeçilen: {GetHierarchyPath(chosen.transform)}");
            }
        }

        if (chosen == null)
        {
            Debug.LogWarning($"[GameManager] Spawn bulunamadı. '{sceneSpecific}' veya 'PlayerStart' ekleyin.");
            return;
        }

        var cc = _player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        var pos = chosen.transform.position; pos.y += 0.03f;
        _player.transform.SetPositionAndRotation(pos, chosen.transform.rotation);

        var agent = _player.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.Warp(_player.transform.position);

        if (cc != null) cc.enabled = true;

        Debug.Log($"[GameManager] Spawn -> {GetHierarchyPath(chosen.transform)} @ {chosen.transform.position}");
    }

    private static string GetHierarchyPath(Transform t)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder(t.name);
        while (t.parent != null) { t = t.parent; sb.Insert(0, t.name + "/"); }
        return sb.ToString();
    }

    public void EnablePortal()
    {
        Debug.Log("[GameManager] EnablePortal çağrıldı!");
        
        // Portal objesini bul ve aktif et
        var portal = GameObject.Find("Portal");
        if (portal != null)
        {
            portal.SetActive(true);
            Debug.Log("[GameManager] Portal aktif edildi.");
        }
        else
        {
            Debug.LogWarning("[GameManager] Portal objesi bulunamadı!");
        }
    }

    // ADDED: Robust spawn routine (bekle + birkaç frame final konum uygula)
    private IEnumerator PlacePlayerStartRoutine()
    {
        // 1 frame bekle
        yield return null;

        if (_player == null)
            _player = FindFirstObjectByType<Player>();
        if (_player == null) yield break;

        // Seçim: <SceneName>_PlayerStart -> tek "PlayerStart" -> deterministik seçim
        var scene = SceneManager.GetActiveScene();
        string sceneSpecific = scene.name + "_PlayerStart";
        GameObject chosen = GameObject.Find(sceneSpecific);

        if (chosen == null)
        {
            var all = Resources.FindObjectsOfTypeAll<Transform>()
                .Where(t =>
                    t.gameObject.activeInHierarchy &&
                    t.gameObject.scene == scene &&
                    t.name == "PlayerStart")
                .Select(t => t.gameObject)
                .ToList();

            if (all.Count == 1)
            {
                chosen = all[0];
            }
            else if (all.Count > 1)
            {
                chosen = all.OrderBy(go => GetHierarchyPath(go.transform)).First();
                Debug.LogWarning(
                    "[GameManager] Birden fazla 'PlayerStart' bulundu. Deterministik seçim yapıldı:\n" +
                    string.Join("\n", all.Select(go => "- " + GetHierarchyPath(go.transform))) +
                    $"\nSeçilen: {GetHierarchyPath(chosen.transform)}");
            }
        }

        if (chosen == null)
        {
            Debug.LogWarning($"[GameManager] Spawn bulunamadı. '{sceneSpecific}' veya 'PlayerStart' ekleyin.");
            yield break;
        }

        var cc = _player.GetComponent<CharacterController>();
        var agent = _player.GetComponent<UnityEngine.AI.NavMeshAgent>();

        if (cc != null) cc.enabled = false;
        if (agent != null) agent.enabled = false;

        // Birkaç frame üst üste uygula (diğer sistemler ezemesin)
        for (int i = 0; i < 3; i++)
        {
            var pos = chosen.transform.position; pos.y += 0.03f;
            _player.transform.SetPositionAndRotation(pos, chosen.transform.rotation);
            yield return new WaitForEndOfFrame();
        }

        if (agent != null)
        {
            agent.enabled = true;
            agent.Warp(_player.transform.position);
        }
        if (cc != null) cc.enabled = true;

        Debug.Log($"[GameManager] Spawn -> {GetHierarchyPath(chosen.transform)} @ {chosen.transform.position}");
    }
}
