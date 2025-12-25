using System;
using Unity.VisualScripting;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    [SerializeField, Tooltip("Teleport hedef Transform'u")]
    private Transform destination; // Her sahnede sadece bunu ata

    [SerializeField, Tooltip("Çarpışan nesnenin beklenen Tag'i")]
    private string playerTag = "Player";
    

    private void Reset()
    {
        // Bileşen eklendiğinde varsayılanları doldur
        if (string.IsNullOrEmpty(playerTag)) playerTag = "Player";
        if (destination == null)
        {
            var child = transform.Find("Destination");
            if (child != null) destination = child;
        }
    }

    private void OnValidate()
    {
        // Inspector değiştikçe varsayılanı koru
        if (destination == null)
        {
            var child = transform.Find("Destination");
            if (child != null) destination = child;
        }

        if (string.IsNullOrEmpty(playerTag))
            playerTag = "Player";
    }

    private void Start()
    {
        if (destination == null)
        {
            Debug.LogError("[Teleport]: 'destination' atanmadı.", this);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (destination == null) return;

        // Tag boşsa güvenli şekilde varsayılanı kullan
        if (string.IsNullOrEmpty(playerTag))
            playerTag = "Player";

        if (!other.CompareTag(playerTag)) return;

        var cc = other.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        other.transform.SetPositionAndRotation(destination.position, destination.rotation);

        if (gameObject.tag == "ChaseStartTime")
        {
            SupermarketBox.IsRobbed=true;
        }

        if (cc != null) cc.enabled = true;
    }
}
