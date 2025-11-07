using UnityEngine;

public class CopBaton : MonoBehaviour
{
    [SerializeField] int DamageAttack;
    [SerializeField] AudioClip SingleAttack;
    AudioSource playerAudio;
    private bool hasDealtDamage = false;
    private void Start()
    {
        playerAudio = GetComponent<AudioSource>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && !hasDealtDamage)
        {
            SaveScript.Health-=DamageAttack;
            //other.transform.gameObject.SendMessage("GetHitted");
            hasDealtDamage=true;
        }
    }
    

    public void EnableDamage()
    {
        hasDealtDamage = false;
    }
    public void DisableDamage()
    {
        hasDealtDamage=true;
    }
    public void PlayerAttackSound()
    {
            playerAudio.clip = SingleAttack;
            playerAudio.Play();
            hasDealtDamage=false;   
    }

   
}
