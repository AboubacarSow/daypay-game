using UnityEngine;

public class CopBaton : MonoBehaviour
{
    int _damageAttack=1;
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
            SaveScript.Health-=_damageAttack;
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
