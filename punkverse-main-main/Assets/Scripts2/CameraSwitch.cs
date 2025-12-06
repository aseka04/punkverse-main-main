using UnityEngine;
using Cinemachine;

public class CameraSwitch : MonoBehaviour
{
    [Header("Камеры Cinemachine")]
    public CinemachineVirtualCamera menuCam;
    public CinemachineVirtualCamera playerCam;
    
    [Header("UI и Игрок")]
    // Добавьте ссылку на Canvas, чтобы скрыть его после старта
    public GameObject menuCanvas; 
    public GameObject playerCharacter; // Ссылка на PlayerArmature

    void Start()
    {
        // Убедимся, что при старте приоритет у камеры меню (20 > 10)
        menuCam.Priority = 20; 
        playerCam.Priority = 10;
        
        // Остановка игрового времени при запуске меню
        Time.timeScale = 0f;
        
        // Показываем курсор
        Cursor.lockState = CursorLockMode.None;
        
        // Скрываем игрока в меню (опционально, но рекомендуется)
        if (playerCharacter != null)
        {
            playerCharacter.SetActive(false);
        }
    }

    // Эта функция вызывается кнопкой "New Game"
    public void StartGame()
    {
        // 1. ПЕРЕКЛЮЧЕНИЕ КАМЕРЫ (меняем приоритеты)
        // Теперь приоритет игрока выше (20)
        menuCam.Priority = 10;
        playerCam.Priority = 20;
        
        // 2. ВОЗОБНОВЛЕНИЕ ИГРЫ
        Time.timeScale = 1f;
        
        // 3. СКРЫТИЕ МЕНЮ И АКТИВАЦИЯ ИГРОКА
        menuCanvas.SetActive(false);
        if (playerCharacter != null)
        {
            playerCharacter.SetActive(true);
        }

        // 4. Блокировка курсора для игрового процесса
        Cursor.lockState = CursorLockMode.Locked;
    }
}