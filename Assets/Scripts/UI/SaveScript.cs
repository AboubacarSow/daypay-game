using UnityEngine;

public class SaveScript : MonoBehaviour
{
    public static float AmmoAmt;
    public static int Health;
    public static float Score;
    public static float EnemyHealth;
    public static bool isPlayerDead = false;
    [SerializeField] GameObject _deathpanel;
    void Start()
    {
        Health = 5;
        AmmoAmt = 10f;
        Score = 0f;
        EnemyHealth = 3;
    }
    private void Update()
    {
        if (Health <= 0)
        {
            //Time.timeScale = 0f;
            isPlayerDead=true;
            _deathpanel.SetActive(true);
        }
    }


}
