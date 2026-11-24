using UnityEngine;
using UnityEngine.SceneManagement; // Добавили для проверки имени сцены

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    private bool isPaused = false;

    void Start()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        // ТЕСТ: проверяем, работает ли вообще скрипт
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Скрипт живой! Пробел нажат.");
        }

        // ТЕСТ: проверяем, ловит ли он Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape нажат! Пытаюсь открыть меню...");
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void OpenSettings()
    {
        Debug.Log("Настройки");
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene("MainMenu");
        }
    }
}