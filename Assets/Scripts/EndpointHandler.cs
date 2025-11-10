using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EndpointHandler : MonoBehaviour
{
    [SerializeField] GameObject _gameOverMenu;

    private void Start()
    {
        _gameOverMenu.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        var enemies = FindObjectsByType<NavMeshAgent>
            (FindObjectsInactive.Exclude,
            FindObjectsSortMode.None);
        var iscompleted = enemies.Length == 0 && other.CompareTag("Player");
        if (iscompleted)
        {
            _gameOverMenu.SetActive(true);
        } 
    }
}
