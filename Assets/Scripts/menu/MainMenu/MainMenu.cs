using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string _nameScene;

    private void Start()
    {
        SoundManager.Instance.PlayMenuMusic();
    }

    public void PlayGame()
    {
        SoundManager.Instance.PlayUIButtonSound();

        SoundManager.Instance.StopMenuMusic();
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(_nameScene);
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