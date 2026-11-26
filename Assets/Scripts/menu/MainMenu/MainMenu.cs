using System.Collections;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string _nameScene; // Имя сцены для загрузки
    [SerializeField] private GameObject _startButton;
    public float glitchDuration = 1.5f; // Длительность эффекта

    private void Start()
    {
        SoundManager.Instance.PlayMenuMusic();
    }

    public void PlayGame()
    {
        SoundManager.Instance.PlayUIButtonSound();
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        SoundManager.Instance.StopMenuMusic();
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(_nameScene);
        }

        TextGlitch glitch = _startButton.GetComponent<TextGlitch>();
        if (glitch != null)
        {
            StartCoroutine(glitch.Scramble(glitchDuration));
        }
        yield return new WaitForSecondsRealtime(0.2f);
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