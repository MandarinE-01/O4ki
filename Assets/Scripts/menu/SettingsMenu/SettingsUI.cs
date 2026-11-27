using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("UI Элементы")]
    public Slider volumeSlider;
    public Slider sensitivitySlider;

    void Start()
    {
        // При открытии меню ставим ползунки на текущие значения
        if (SettingsManager.Instance != null)
        {
            volumeSlider.value = SettingsManager.Instance.MasterVolume;
            sensitivitySlider.value = SettingsManager.Instance.Sensitivity;
        }

        // Подписываем ползунки на изменение значений
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
    }

    private void OnVolumeChanged(float value)
    {
        SettingsManager.Instance.SetVolume(value);
    }

    private void OnSensitivityChanged(float value)
    {
        SettingsManager.Instance.SetSensitivity(value);
    }

    // Метод для кнопки "Назад"
    public void CloseSettings()
    {
        gameObject.SetActive(false); // Просто выключаем панель
    }
}