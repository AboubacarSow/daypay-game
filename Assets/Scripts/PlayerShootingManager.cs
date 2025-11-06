using UnityEngine;
using StarterAssets;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
public class PlayerShootingManager : MonoBehaviour
{
    [SerializeField] Transform MuzzleSpawn;
    [SerializeField] Transform BulletPos;
    [SerializeField] GameObject MuzzleFlash;
    [SerializeField] GameObject Bullet;
    [SerializeField] GameObject BloodFX;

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
    }
    // Update is called once per frame
    void Update()
    {
        if(_input.aim && _input.shoot)
        {
            playerAudio.clip = SingleShoot;
            playerAudio.Play();
            Instantiate(MuzzleFlash,MuzzleSpawn.position,MuzzleSpawn.rotation);
            SaveScript.AmmoAmt--;
            Fire();   
        }
    }

   

    void Fire()
    {
        var(direction, target, targetname, hitNormal) = GetDirection();
        GameObject bullet = Instantiate(Bullet, BulletPos.position, BulletPos.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null) 
        {
            rb.AddForce(direction * BulletSpeed, ForceMode.VelocityChange);
        }
        if (targetname == "EnemyAi")
        {
            Debug.Log($"Target Name:[{targetname}]");
            Instantiate(BloodFX, target, Quaternion.LookRotation(hitNormal));
        }
        //Instantiate(BloodFX, target, Quaternion.LookRotation(hitNormal));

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
