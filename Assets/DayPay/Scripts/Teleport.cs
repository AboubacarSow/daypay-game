using System;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    private GameManager _gameManager;

    private void Start()
    {
        var gmObj = GameObject.Find("GameManager");
        if (gmObj != null)
        {
            _gameManager = gmObj.GetComponent<GameManager>();
        }
        else
        {
            Debug.LogError("GameManager objesi sahnede bulunamadı!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && _gameManager != null)
        {
            _gameManager.PortalEntered();
        }
    }
}
