using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    [Header("UI Элементы")]
    public Image darkBackground;
    public GameObject buttonsContainer;
    public GameObject deathText; // ДОБАВИЛИ: ссылка на текст

    [Header("Настройки")]
    public float fadeSpeed = 1f;

    private MovementScript movementScript;

    void Start()
    {
        movementScript = MovementScript.Instance;
        movementScript.OnDie += ShowDeathScreen;

        // При старте игры прячем кнопки И текст
        buttonsContainer.SetActive(false);
        deathText.SetActive(false); // Прячем текст

        // Делаем фон прозрачным
        Color color = darkBackground.color;
        color.a = 0f;
        darkBackground.color = color;
    }

    public void ShowDeathScreen()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        Debug.Log("Затемнение");
        // Плавно затемняем экран
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            darkBackground.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        // Когда экран потемнел, показываем кнопки И текст
        deathText.SetActive(true);
        buttonsContainer.SetActive(true);
    }

    public void RestartGame()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIButtonSound();
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayUIButtonSound();
        }
        Time.timeScale = 1f;
        if (SceneLoader.Instance != null)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.StopAmbient();
            }
            SceneLoader.Instance.LoadScene("MainMenu");
        }
    }
}