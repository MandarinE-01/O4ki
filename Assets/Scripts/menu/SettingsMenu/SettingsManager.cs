using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Wwise Настройки")]
    // Твой друг дал этот тип. Сюда мы перетащим RTPC из Wwise Picker
    [SerializeField] private AK.Wwise.RTPC masterVolumeRTPC;

    public float MasterVolume { get; private set; }
    public float Sensitivity { get; private set; }

    private void Awake()
    {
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
        // Загружаем сохранения. По умолчанию ставим 50 (для Wwise это часто 0-100)
        MasterVolume = PlayerPrefs.GetFloat("Volume", 50f);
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
        // Применяем громкость через Wwise
        if (masterVolumeRTPC != null)
        {
            Debug.Log(masterVolumeRTPC.GetGlobalValue());
            masterVolumeRTPC.SetGlobalValue(MasterVolume);
        }
        else
        {
            Debug.LogWarning("Wwise RTPC не привязан в SettingsManager!");
        }
    }
}