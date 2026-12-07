using UnityEngine;
using UnityEngine.UI;
using TMPro; // Добавь, если хочешь выводить текст с цифрой сенсы

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private GameObject _hideTab;
    [SerializeField] private GameObject _settingsTab;

    [Header("UI Элементы (Звук)")]
    public Slider MasterVolumeSlider;
    public Slider MusicVolumeSlider;
    public Slider SFXVolumeSlider;
    public Slider UIVolumeSlider;

    [Header("UI Элементы (Сенса)")]
    public Slider SensitivitySlider;
    // public TextMeshProUGUI SensitivityValueText; // Раскомментируй, если есть текст для цифры

    void Start()
    {
        if (SettingsManager.Instance != null)
        {
            // ИСПРАВЛЕНО: каждый ползунок берет свое значение, а не MasterVolume
            MasterVolumeSlider.value = SettingsManager.Instance.MasterVolume;
            MusicVolumeSlider.value = SettingsManager.Instance.MusicVolume;
            SFXVolumeSlider.value = SettingsManager.Instance.SFXVolume;
            UIVolumeSlider.value = SettingsManager.Instance.UIVolume;

            // Инициализация сенсы
            SensitivitySlider.value = SettingsManager.Instance.Sensitivity;
        }

        // Подписываем ползунки на изменение значений
        MasterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeSliderChanged);
        MusicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderChanged);
        SFXVolumeSlider.onValueChanged.AddListener(OnSFXVolumeSliderChanged);
        UIVolumeSlider.onValueChanged.AddListener(OnUIVolumeSliderChanged);

        SensitivitySlider.onValueChanged.AddListener(OnSensitivitySliderChanged);
    }

    public void OnMasterVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null) SettingsManager.Instance.SetMasterVolume(newValue);
    }
    public void OnMusicVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null) SettingsManager.Instance.SetMusicVolume(newValue);
    }
    public void OnSFXVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null) SettingsManager.Instance.SetSFXVolume(newValue);
    }
    public void OnUIVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null) SettingsManager.Instance.SetUIVolume(newValue);
    }

    // НОВОЕ: Изменение сенсы
    public void OnSensitivitySliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetSensitivity(newValue);
        }

        // if (SensitivityValueText != null) 
        //     SensitivityValueText.text = newValue.ToString("F1");
    }

    public void CloseSettings()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();
        _hideTab.SetActive(true);
        _settingsTab.SetActive(false);
    }

    public void OpenSettings()
    {
        if (SoundManager.Instance != null) SoundManager.Instance.PlayUIButtonSound();
        _hideTab.SetActive(false);
        _settingsTab.SetActive(true);
    }
}