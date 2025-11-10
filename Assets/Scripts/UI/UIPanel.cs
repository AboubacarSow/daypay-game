using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Health;
    [SerializeField] TextMeshProUGUI Ammo;
    [SerializeField] TextMeshProUGUI Score;
    [SerializeField] TextMeshProUGUI HighScore;
    void Start()
    {

    }

    void Update()
    {
        Health.text = SaveScript.Health.ToString();
        Ammo.text =(SaveScript.AmmoAmt>0 ?SaveScript.AmmoAmt.ToString(): "0");
        Score.text = SaveScript.Score.ToString();
        
    }
    private void OnEnable()
    {
        HighScore.text = SaveScript.Score.ToString();
    }
}