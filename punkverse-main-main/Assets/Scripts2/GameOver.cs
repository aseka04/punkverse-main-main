using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    void Update()
    {
     
    // Всегда показываем курсор в меню Game Over
    UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }

    public void RestartButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Level1");

        // После рестарта скрываем курсор
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }

    public void ExitButton()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");

        // Чтобы в главном меню курсор был видим
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }
}
