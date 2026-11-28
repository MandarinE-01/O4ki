using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("UI Элементы")]
    public Slider MasterVolumeSlider;
    public Slider MusicVolumeSlider;
    public Slider SFXVolumeSlider;
    public Slider UIVolumeSlider;
    public Slider sensitivitySlider;

    void Start()
    {
        if (SettingsManager.Instance != null)
        {
            MasterVolumeSlider.value = SettingsManager.Instance.MasterVolume;
            MusicVolumeSlider.value = SettingsManager.Instance.MasterVolume;
            SFXVolumeSlider.value = SettingsManager.Instance.MasterVolume;
            UIVolumeSlider.value = SettingsManager.Instance.MasterVolume;
            sensitivitySlider.value = SettingsManager.Instance.Sensitivity;
        }

        // Подписываем ползунки на изменение значений
        MasterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeSliderChanged);
        MusicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderChanged);
        SFXVolumeSlider.onValueChanged.AddListener(OnSFXVolumeSliderChanged);
        UIVolumeSlider.onValueChanged.AddListener(OnUIVolumeSliderChanged);
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }


    public void OnMasterVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetMasterVolume(newValue);
        }
    }
    public void OnMusicVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetMusicVolume(newValue);
        }
    }
    public void OnSFXVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetSFXVolume(newValue);
        }
    }
    public void OnUIVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetUIVolume(newValue);
        }
    }

    private void OnSensitivityChanged(float value)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetSensitivity(value);
        }
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);
    }
}