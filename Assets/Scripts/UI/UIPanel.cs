using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Health;
    [SerializeField] TextMeshProUGUI Ammo;
    [SerializeField] TextMeshProUGUI Score;
    void Start()
    {

    }

    void Update()
    {
        Health.text = SaveScript.Health.ToString();
        Ammo.text = SaveScript.AmmoAmt.ToString();
        Score.text = SaveScript.Score.ToString();
    }
}