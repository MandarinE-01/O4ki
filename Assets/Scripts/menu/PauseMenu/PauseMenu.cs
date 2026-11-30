using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Элементы")]
    public GameObject pauseMenuPanel;
    public GameObject settingsPanel; // НОВОЕ: Ссылка на панель настроек

    private bool isPaused = false;

    void Start()
    {
        pauseMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false); // Прячем настройки при старте
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void ResumeGame()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIButtonSound();
            SoundManager.Instance.TimelineResume();
        }
        pauseMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false); // Закрываем настройки при продолжении
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void PauseGame()
    {
        if (SoundManager.Instance != null)
        { 
            SoundManager.Instance.PlayUIButtonSound();
        SoundManager.Instance.TimelineStop();
        }
       
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void OpenSettings()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayUIButtonSound();
        // Включаем панель настроек, если она привязана
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Ошибка: Панель настроек не привязана в PauseMenu!");
        }
    }

    public void LoadMainMenu()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayUIButtonSound();
        Time.timeScale = 1f;
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene("MainMenu");
        }
    }
}