using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Wwise Настройки")]
    [SerializeField] private AK.Wwise.RTPC masterVolumeRTPC;
    [SerializeField] private AK.Wwise.RTPC musicVolumeRTPC;
    [SerializeField] private AK.Wwise.RTPC SFXVolumeRTPC;
    [SerializeField] private AK.Wwise.RTPC UIVolumeRTPC;

    // Громкости
    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public float UIVolume { get; private set; }

    // НОВОЕ: Чувствительность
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
        // Загружаем громкость
        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 100f);
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 100f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 100f);
        UIVolume = PlayerPrefs.GetFloat("UIVolume", 100f);

        // Загружаем сенсу (по умолчанию 1)
        Sensitivity = PlayerPrefs.GetFloat("Sensitivity", 1f);

        ApplySettings();
    }

    public void SetMasterVolume(float volume)
    {
        MasterVolume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        ApplySettings();
    }
    public void SetMusicVolume(float volume)
    {
        MusicVolume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
        ApplySettings();
    }
    public void SetSFXVolume(float volume)
    {
        SFXVolume = volume;
        PlayerPrefs.SetFloat("SFXVolume", volume);
        ApplySettings();
    }
    public void SetUIVolume(float volume)
    {
        UIVolume = volume;
        PlayerPrefs.SetFloat("UIVolume", volume);
        ApplySettings();
    }

    // НОВОЕ: Сохранение сенсы
    public void SetSensitivity(float sensitivity)
    {
        Sensitivity = sensitivity;
        PlayerPrefs.SetFloat("Sensitivity", sensitivity);
    }

    private void ApplySettings()
    {
        if (masterVolumeRTPC != null)
        {
            masterVolumeRTPC.SetGlobalValue(MasterVolume);
            musicVolumeRTPC.SetGlobalValue(MusicVolume);
            SFXVolumeRTPC.SetGlobalValue(SFXVolume);
            UIVolumeRTPC.SetGlobalValue(UIVolume);
        }
        else
        {
            Debug.LogWarning("Wwise RTPC не привязан в SettingsManager!");
        }
    }
}