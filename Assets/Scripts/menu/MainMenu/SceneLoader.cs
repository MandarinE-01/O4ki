using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance; // Синглтон, чтобы обращаться к скрипту из любого места

    [Header("Настройки затемнения")]
    public Image fadeImage; // Сюда перетащим черный экран
    public float fadeSpeed = 1.5f; // Скорость затемнения (1.5 секунды)

    private void Awake()
    {
        // Делаем так, чтобы этот объект не удалялся при загрузке новой сцены
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Метод для запуска загрузки
    public void LoadScene(string sceneName)
    {
        if(SoundManager.Instance != null)
        {
            SoundManager.Instance.StopAmbient();
            SoundManager.Instance.StopMenuMusic();
        }
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        // 1. Плавно затемняем экран
        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime * fadeSpeed;
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        // Ждем чуть-чуть, чтобы глаз успел привыкнуть к темноте
        yield return new WaitForSeconds(0.2f);

        // 2. Загружаем сцену
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Ждем, пока сцена загрузится в фоне (пока экран черный)
        while (!operation.isDone)
        {
            yield return null;
        }

        // 3. Плавно убираем затемнение (растемнение)
        while (alpha > 0f)
        {
            alpha -= Time.deltaTime * fadeSpeed;
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
    }
}