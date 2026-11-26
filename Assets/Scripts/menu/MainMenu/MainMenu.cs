using System.Collections;
using UnityEngine;
using UnityEngine.UI; // Обязательно добавили для работы с Image (затемнением)

public class MainMenu : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private string _nameScene; // Имя сцены для загрузки
    [SerializeField] private Image _fadeScreen; // Сюда перетащим черный экран
    public float glitchDuration = 1.5f; // Длительность эффекта

    private void Start()
    {
        SoundManager.Instance.PlayMenuMusic();
    }

    public void PlayGame()
    {
        // Запускаем звук нажатия кнопки (если нужно)
        SoundManager.Instance.PlayUIButtonSound();
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // 1. Находим кнопку и запускаем глитч текста (БЕЗ yield, чтобы он работал параллельно!)
        TextGlitch glitch = GameObject.Find("StartButton").GetComponent<TextGlitch>();
        if (glitch != null)
        {
            StartCoroutine(glitch.Scramble(glitchDuration));
        }

        // 2. Параллельно с глитчем плавно затемняем экран
        float timer = 0f;
        while (timer < glitchDuration)
        {
            // Используем unscaledDeltaTime, чтобы затемнение работало даже если игра на паузе
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0f, 1f, timer / glitchDuration);

            if (_fadeScreen != null)
            {
                _fadeScreen.color = new Color(0, 0, 0, alpha); // Затемняем
            }
            yield return null;
        }

        // Ждем, пока глитч точно закончится (на всякий случай)
        yield return new WaitForSecondsRealtime(0.2f);

        // 3. Когда текст отглитчил и экран черный — загружаем игру
        if (SceneLoader.Instance != null)
        {
            // Используем переменную _nameScene, которую ты задал в Инспекторе
            SceneLoader.Instance.LoadScene(_nameScene);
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