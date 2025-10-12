using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Player Settings")]
    public int health = 100;
    public int money = 0;
    public bool hasMasterKey = false;
    
    private static Player instance;
    
    private void Awake()
    {
        // Singleton pattern - sadece bir player olsun
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject); // Fazla player'ları yok et
        }
    }
    
    // GameManager'ın çağırabileceği fonksiyon
    public void SetPosition(Vector3 newPosition)
    {
        transform.position = newPosition;
    }
    
    // Player durumunu sıfırla (yeni oyun için)
    public void ResetPlayer()
    {
        health = 100;
        money = 0;
        hasMasterKey = false;
    }
}