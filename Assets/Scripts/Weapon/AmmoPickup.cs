 using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] float AmmoPicked;
    [SerializeField] AudioClip pickupSingle;
    [SerializeField] GameObject AmmoMsg;
    AudioSource _pickAudio;

    private void Start()
    {
        _pickAudio = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("AmmoPick"))
        {
            SaveScript.AmmoAmt +=AmmoPicked ;
            Debug.Log("On trigger enter detected");
            //To do: Play pick up sound
            PickupSound();
            Destroy(other.gameObject,0.2f);
            AmmoMsg.SetActive(false);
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
