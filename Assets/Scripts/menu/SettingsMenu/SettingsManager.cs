using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    [Header("Wwise Настройки")]
    // Твой друг дал этот тип. Сюда мы перетащим RTPC из Wwise Picker
    [SerializeField] private AK.Wwise.RTPC masterVolumeRTPC;
    [SerializeField] private AK.Wwise.RTPC musicVolumeRTPC;
    [SerializeField] private AK.Wwise.RTPC SFXVolumeRTPC;
    [SerializeField] private AK.Wwise.RTPC UIVolumeRTPC;

    public float MasterVolume { get; private set; }
    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public float UIVolume { get; private set; }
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
        MasterVolume = PlayerPrefs.GetFloat("MasterVolume", 100f);
        MusicVolume = PlayerPrefs.GetFloat("MusicVolume", 100f);
        SFXVolume = PlayerPrefs.GetFloat("SFXVolume", 100f);
        UIVolume = PlayerPrefs.GetFloat("UIVolume", 100f);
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
            masterVolumeRTPC.SetGlobalValue(MasterVolume);
            musicVolumeRTPC.SetGlobalValue(MusicVolume);
            SFXVolumeRTPC.SetGlobalValue(SFXVolume);
            UIVolumeRTPC.SetGlobalValue(UIVolume);
            Debug.Log(masterVolumeRTPC.GetGlobalValue());
            Debug.Log(musicVolumeRTPC.GetGlobalValue());
            Debug.Log(SFXVolumeRTPC.GetGlobalValue());
            Debug.Log(UIVolumeRTPC.GetGlobalValue());
        }
        else
        {
            Debug.LogWarning("Wwise RTPC не привязан в SettingsManager!");
        }
    }
}