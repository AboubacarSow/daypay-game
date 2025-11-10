using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 10f;

    void Start()
    {
        Destroy(gameObject, lifeTime); 
    }

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector3.forward);
    }
    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"Bullet hit: {collision.transform.name}");
        Destroy(gameObject);
    }
}
