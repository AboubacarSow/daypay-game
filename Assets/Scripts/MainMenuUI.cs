using Pdays.Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField]
    private UIDocument _document;
    
    [SerializeField]
    private GameManager _gameManager;
    
    void OnEnable()
    {
        VisualElement root = _document.rootVisualElement;

        Button startBtn = root.Q<Button>("StartBtn");

        startBtn.clicked += () =>
        {
            _gameManager.LoadScene(nameof(SceneName.Level_1));
        };
    }
}
