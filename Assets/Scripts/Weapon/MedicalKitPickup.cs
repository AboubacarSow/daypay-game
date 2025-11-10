using UnityEngine;

public class MedicalKitPickup : MonoBehaviour
{
    [SerializeField] int _healthValue=25;
    [SerializeField] AudioClip pickupSingle;
    [SerializeField] GameObject HealthMsg;
    AudioSource _pickAudio;

    private void Start()
    {
        _pickAudio = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("MedicalKit"))
        {
            SaveScript.Health += _healthValue;
            Debug.Log("On trigger enter detected");
            PickupSound();
            Destroy(other.gameObject, 0.2f);
            HealthMsg.SetActive(false);
        }
    }

    void PickupSound()
    {
        _pickAudio.clip = pickupSingle;
        _pickAudio.loop = false;
        _pickAudio.pitch = 1;
        _pickAudio.Play();
    }
}