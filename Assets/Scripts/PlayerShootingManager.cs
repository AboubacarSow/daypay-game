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
        GameObject bullet = Instantiate(Bullet, BulletPos.position, BulletPos.rotation);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null) 
        {
            rb.AddForce(GetDirection() * BulletSpeed, ForceMode.VelocityChange);
        }
    }

    Vector3 GetDirection()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Vector3 targetPoint;

        if (Physics.Raycast(ray, out hit, 1000))
        {
            targetPoint = hit.point;
            if (hit.transform.CompareTag("EnemyAi"))
            {
                Instantiate(BloodFX, targetPoint, Quaternion.LookRotation(hit.normal));
            }
        }
        else
        {
            // si rien n'est touché, tire très loin dans la direction de la caméra
            targetPoint = ray.origin + ray.direction * 1000f;
        }
        Vector3 diretion= targetPoint.normalized;
        return diretion;
    }
}
