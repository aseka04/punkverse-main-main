using UnityEngine;

public class Pause : MonoBehaviour
{
    public GameObject container;
    public static bool GameIsPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            container.SetActive(true);
            Time.timeScale = 0;
            //if (GameIsPaused) ResumeButton();
            //else PauseButton();
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }
    }
    public void ResumeButton()
    {
        container.SetActive(false);
        Time.timeScale = 1f;

        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }

    public void MainMenuButton()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        //Time.timeScale = 1f;
        //SceneManager.LoadScene("MainMenu");
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    //public void PauseButton()
    //{
    //    container.SetActive(true);
    //    Time.timeScale = 0f;
    //    GameIsPaused = true;
    //}

    //public void Continue()
    //{
    //    container.SetActive(false);
    //    Time.timeScale = 1;
    //}
}
