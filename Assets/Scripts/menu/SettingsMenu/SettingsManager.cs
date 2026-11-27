using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    // Текущие значения
    public float MasterVolume { get; private set; }
    public float Sensitivity { get; private set; }

    private void Awake()
    {
        // Делаем этот объект вечным
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadSettings()
    {
        // Загружаем сохраненные настройки (если их нет, ставим стандартные)
        MasterVolume = PlayerPrefs.GetFloat("Volume", 0.8f);
        Sensitivity = PlayerPrefs.GetFloat("Sensitivity", 1f);

        ApplySettings();
    }

    public void SetVolume(float volume)
    {
        MasterVolume = volume;
        PlayerPrefs.SetFloat("Volume", volume);
        ApplySettings();
    }

    public void SetSensitivity(float sensitivity)
    {
        Sensitivity = sensitivity;
        PlayerPrefs.SetFloat("Sensitivity", sensitivity);
    }

    private void ApplySettings()
    {
        // Применяем громкость ко всем звукам игры
        AudioListener.volume = MasterVolume;
    }
}