using UnityEngine;
using TMPro.Examples;
using UnityEngine.SceneManagement;


public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject InGameMenuUI;
    private CameraController cameraScript;
    public GameObject gameOverMenu;

    void Start()
    {
        cameraScript = Camera.main.GetComponent<CameraController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (SaveScript.Health <= 0)
        {
            TriggerGameOver();
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    void TriggerGameOver()
    {
        if (gameOverMenu.activeSelf) return;

        Time.timeScale = 0f;

        gameOverMenu.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Resume()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (cameraScript != null) cameraScript.enabled = true;

        Time.timeScale = 1f;
        InGameMenuUI.SetActive(false);
        GameIsPaused = false;
    }

    void Pause()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (cameraScript != null) cameraScript.enabled = false;

        Time.timeScale = 0f;
        InGameMenuUI.SetActive(true);
        GameIsPaused = true;
    }

    public void NextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
