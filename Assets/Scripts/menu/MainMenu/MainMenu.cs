using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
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
        Debug.Log("Кнопка 'Разработчики' нажата!");
    }

    public void QuitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit();
    }
}