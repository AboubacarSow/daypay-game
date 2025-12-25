using UnityEngine;
using TMPro.Examples;
using UnityEngine.SceneManagement;


public class InGameMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;
    public GameObject InGameMenuUI;
    private CameraController cameraScript;

    void Start()
    {
        cameraScript = Camera.main.GetComponent<CameraController>();
    }

    void Update()
    {
       
        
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
        Time.timeScale = 1f;
        //Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex,LoadSceneMode.Single);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
