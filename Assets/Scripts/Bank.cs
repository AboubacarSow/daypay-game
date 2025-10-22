using UnityEngine;

public class Bank : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            Debug.Log("Bank robbed!");

            if (!gm.IsBankRobbed)
            {
                gm.IsBankRobbed = true;
                gm.EnablePortal();
            }
        }
    }
}
