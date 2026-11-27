using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("UI Элементы")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;

    void Start()
    {
        if (SettingsManager.Instance != null)
        {
            volumeSlider.value = SettingsManager.Instance.MasterVolume;
            sensitivitySlider.value = SettingsManager.Instance.Sensitivity;
        }

        // Подписываем ползунки на изменение значений
        volumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }

    // Этот метод из кода твоего друга, но адаптированный под нашу систему сохранений
    public void OnVolumeSliderChanged(float newValue)
    {
        if (SettingsManager.Instance != null)
        {
            SettingsManager.Instance.SetVolume(newValue);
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