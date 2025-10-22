using UnityEngine;
using UnityEngine.SceneManagement;

public class EndpointHandler : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Sadece sahne geçişini tetikle; konumlandırmayı GameManager yapacak.
        if (gameManager != null)
        {
            gameManager.PortalEntered();
        }
        else
        {
            Debug.LogError("GameManager not found in the scene.");
        }
    }
}
