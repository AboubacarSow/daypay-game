using UnityEngine;
using StarterAssets;
public class PlayerShooting : MonoBehaviour
{
    [SerializeField] Transform MuzzleSpawn;
    [SerializeField] GameObject MuzzleFlash;
    StarterAssetsInputs _input;
    AimStateManager _currentState;

    private void Start()
    {
        _input=GetComponent<StarterAssetsInputs>();
        
    }
    // Update is called once per frame
    void Update()
    {
        if(_input.aim && _input.shoot)
        {
            Debug.Log($"Value Aim:[{_input.aim}] and Shoot: [{_input.shoot}]");
            Instantiate(MuzzleFlash,MuzzleSpawn.position,MuzzleSpawn.rotation);
        }
    }
}
