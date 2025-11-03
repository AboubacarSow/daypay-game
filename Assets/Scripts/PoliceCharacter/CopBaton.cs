using UnityEngine;

public class CopBaton : MonoBehaviour
{
    private int collisionNumber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("CopBaton script's working");
        collisionNumber = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collisionNumber++;
            Debug.Log($"Collision: [{collisionNumber}]");
        }
    }
}
