using UnityEngine;

public class Bank : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Eğer bankanın collider'ına giren obje "Player" tag'ine sahipse
        if (other.CompareTag("Player"))
        {
            // Sahnedeki ilk GameManager'ı bul
            GameManager gm = FindFirstObjectByType<GameManager>();
            Debug.Log("Bank robbed!");

            // Eğer banka daha önce soyulmamışsa
            if (!gm.IsBankRobbed)
            {
                gm.IsBankRobbed = true;   // Banka soyuldu olarak işaretle
                gm.EnablePortal();        // Portalı (çıkışı) aktif et
            }
        }
    }
}
