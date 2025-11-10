using UnityEngine;
using UnityEngine.SceneManagement;

public class EndpointHandler : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && gameManager is not null)
        {

            gameManager.PortalEntered();
        } 
    }
}
