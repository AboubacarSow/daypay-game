using UnityEngine;

public class SaveScript : MonoBehaviour
{
    public static float AmmoAmt;
    public static int Health;
    public static float Score;
    public static float EnemyHealth;
    void Start()
    {
        Health = 500;
        AmmoAmt = 1000f;
        Score = 0f;
        EnemyHealth = 3;
    }

    void Update()
    {
        
    }
}
