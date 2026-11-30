using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string _nameScene;
    [SerializeField] private Image _fadeScreen;
    [SerializeField] private GameObject _settingsPanel; // Ссылка на панель настроек
    [SerializeField] GameObject _continueButton;
    public float glitchDuration = 1.5f;

    private void Start()
    {
        // Безопасный вызов звука
        if (SoundManager.Instance != null) SoundManager.Instance.PlayMenuMusic();

        if (_continueButton != null)
        {
            _continueButton.SetActive(CheckpointManager.HasSavedGame());
        }
    }

    public void PlayGame()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();
        CheckpointManager.ClearCheckpoint();
        StartCoroutine(PlaySequence(_nameScene));
    }

    public void OpenSettings()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();

        // Если панель привязана в инспекторе, включаем её
        if (_settingsPanel != null)
        {
            _settingsPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Ошибка: Панель настроек не привязана в Инспекторе!");
        }
    }

    public void OpenCredits()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();
        Debug.Log("Кнопка 'Разработчики' нажата!");
    }

    public void QuitGame()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();
        Debug.Log("Выход из игры...");
        Application.Quit();
    }

    private IEnumerator PlaySequence(string sceneToLoad)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.StopMenuMusic();
        TextGlitch glitch = GameObject.Find("StartButton").GetComponent<TextGlitch>();
        if (glitch != null)
        {
            StartCoroutine(glitch.Scramble(glitchDuration));
        }

        float timer = 0f;
        while (timer < glitchDuration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / glitchDuration);
            if (_fadeScreen != null) _fadeScreen.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.2f);

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(sceneToLoad);
        }
    }

    public void ContinueGame()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();

        string savedScene = CheckpointManager.GetSavedSceneName();

        if (!string.IsNullOrEmpty(savedScene))
        {
            StartCoroutine(PlaySequence(savedScene));
        }
        else
        {
            Debug.LogError("Сохранений нет");
        }
    }
}