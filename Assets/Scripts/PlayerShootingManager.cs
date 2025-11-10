using UnityEngine;
using StarterAssets;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using PoliceCharacter.FSM;
public class PlayerShootingManager : MonoBehaviour
{
    [SerializeField] Transform MuzzleSpawn;
    [SerializeField] Transform BulletPos;
    [SerializeField] GameObject MuzzleFlash;
    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject BloodFX;
    [SerializeField] GameObject AmmoMsg;
    [SerializeField] EnemyAiStateManager aimanager;
    [SerializeField] AudioClip SingleShoot;
    StarterAssetsInputs _input;

    AudioSource playerAudio;
     RaycastHit hit;
    readonly float BulletSpeed = 10f;
    private void Start()
    {
        if (Camera.main != null)
            Debug.Log($"Main camera detected: {Camera.main.name}");
        else
            Debug.LogError("No MainCamera found! Check your tags.");
        _input =GetComponent<StarterAssetsInputs>();

        playerAudio = GetComponent<AudioSource>();
        AmmoMsg.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        if(_input.aim && _input.shoot)
        {
            if(SaveScript.AmmoAmt == 0)
            {
                if(SaveScript.Score>0)
                {
                    SaveScript.AmmoAmt = 3 * SaveScript.Score;
                    SaveScript.Score = 0;
                }
                else
                {
                    AmmoMsg.SetActive(true);
                }
            }
            if (SaveScript.AmmoAmt > 0)
            {
                AmmoMsg.SetActive(false);
                playerAudio.clip = SingleShoot;
                playerAudio.Play();
                Instantiate(MuzzleFlash,MuzzleSpawn.position,MuzzleSpawn.rotation);
                Fire();   
                SaveScript.AmmoAmt-=1;
                if (SaveScript.AmmoAmt < 0) SaveScript.AmmoAmt = 0;
            }
        }
    }

   

    void Fire()
    {
        var(direction, target, targetname, hitNormal) = GetDirection();
        GameObject bullet = Instantiate(Bullet, BulletPos.position, BulletPos.rotation);
        if (bullet.TryGetComponent<Rigidbody>(out var rb)) 
        {
            rb.AddForce(direction * BulletSpeed, ForceMode.VelocityChange);
        }
        if (targetname == "EnemyAi")
        {
            Debug.Log($"Target Name:[{targetname}]");
            Instantiate(BloodFX, target, Quaternion.LookRotation(hitNormal));
            aimanager.SwitchState(aimanager.OnShootState);

            SaveScript.EnemyHealth--;
            if(SaveScript.EnemyHealth==0)
            {
                aimanager.SwitchState(aimanager.DeathState);
            }
        }

    }

    (Vector3,Vector3,string,Vector3) GetDirection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 targetPoint;
        bool isHit = false;
        if (Physics.Raycast(ray, out hit, 1000))
        {
            targetPoint = hit.point;
            isHit = true;
        }
        else
        {
            // si rien n'est touché, tire très loin dans la direction de la caméra
            targetPoint = ray.origin + ray.direction * 1000f;
        }
        Vector3 diretion= (targetPoint- BulletPos.position).normalized;
        
        return (diretion,targetPoint,hit.transform.tag,isHit? hit.normal: Vector3.forward);
    }
}
