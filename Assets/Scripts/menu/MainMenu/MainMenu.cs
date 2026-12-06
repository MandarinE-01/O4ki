using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string _nameScene;
    [SerializeField] private Image _fadeScreen;
    [SerializeField] private GameObject _settingsPanel;
    [SerializeField] GameObject _continueButton;
    public float glitchDuration = 1.5f;

    private void Start()
    {
        // Безопасный вызов звука
        if (SoundManager.Instance != null) SoundManager.Instance.PlayMenuMusic();

        // Показываем кнопку "Продолжить" только если есть сохранение
        if (_continueButton != null)
        {
            _continueButton.SetActive(CheckpointManager.HasSavedGame());
        }
    }

    // ДОБАВЛЕН ПАРАМЕТР TextGlitch glitch
    public void PlayGame(TextGlitch glitch)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();

        CheckpointManager.ClearCheckpoint();

        // Передаем глитч в последовательность
        StartCoroutine(PlaySequence(_nameScene, glitch));
    }

    // ДОБАВЛЕН ПАРАМЕТР TextGlitch glitch
    public void ContinueGame(TextGlitch glitch)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();

        string savedScene = CheckpointManager.GetSavedSceneName();

        if (!string.IsNullOrEmpty(savedScene))
        {
            // Передаем глитч в последовательность
            StartCoroutine(PlaySequence(savedScene, glitch));
        }
        else
        {
            Debug.LogError("Сохранений нет");
        }
    }

    public void OpenSettings()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();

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

    // ДОБАВЛЕН ПАРАМЕТР TextGlitch glitch
    private IEnumerator PlaySequence(string sceneToLoad, TextGlitch glitch)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.StopMenuMusic();

        // Запускаем глитч ИМЕННО на той кнопке, которую передали
        if (glitch != null)
        {
            StartCoroutine(glitch.Scramble(glitchDuration));
        }

        // Параллельно делаем затемнение экрана
        float timer = 0f;
        while (timer < glitchDuration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / glitchDuration);
            if (_fadeScreen != null) _fadeScreen.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        yield return new WaitForSecondsRealtime(0.2f);

        // Загружаем сцену
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(sceneToLoad);
        }
    }
}