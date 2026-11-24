using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SoundManager.Instance.PlayUIButtonSound();
        // Вызываем наш загрузчик и говорим ему загрузить сцену.
        // Пока сцены игры нет, пишем "MainMenu", чтобы проверить затемнение.
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene("MainMenu");
        }
        else
        {
            Debug.LogError("SceneLoader не найден на сцене! Добавь его.");
        }
    }

    public void OpenCredits()
    {
        SoundManager.Instance.PlayUIButtonSound();
        Debug.Log("Кнопка 'Разработчики' нажата!");
    }

    public void QuitGame()
    {
        SoundManager.Instance.PlayUIButtonSound();
        Debug.Log("Выход из игры...");
        Application.Quit();
    }
}