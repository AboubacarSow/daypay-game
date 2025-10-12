using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    void OnEnable()
    {
        // UI Document'ın kök elemanını al
        var root = GetComponent<UIDocument>().rootVisualElement;

        // Butonları isimleriyle bul
        var startBtn = root.Q<Button>("StartBtn");
        var quitBtn = root.Q<Button>("QuitBtn");

        // Tıklama olaylarını bağla
        startBtn.clicked += () =>
        {
            // GameManager'daki StartGame fonksiyonunu çağır
            FindObjectOfType<GameManager>().StartGame();
        };

        quitBtn.clicked += () =>
        {
            // GameManager'daki QuitGame fonksiyonunu çağır
            FindObjectOfType<GameManager>().QuitGame();
        };
    }
}
