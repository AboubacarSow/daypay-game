using UnityEngine;

public class SaveScript : MonoBehaviour
{
    public static float AmmoAmt;
    public static int Health;
    public static float Score;
    void Start()
    {
        Health = 500;
        AmmoAmt = 1000f;
        Score = 0f;
    }

    void Update()
    {
        
    }
}
