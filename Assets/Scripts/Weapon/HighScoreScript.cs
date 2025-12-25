using TMPro;
using UnityEngine;

public class HighScoreScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI HighScore;
    private void OnEnable()
    {
        HighScore.text = SaveScript.Score.ToString();
    }
}