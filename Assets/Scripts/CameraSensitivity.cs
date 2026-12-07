using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineInputAxisController))]
public class CameraSensitivity : MonoBehaviour
{
    private CinemachineInputAxisController inputController;
    private float baseGainX;
    private float baseGainY;

    void Start()
    {
        inputController = GetComponent<CinemachineInputAxisController>();

        // Запоминаем стандартную скорость вращения камеры (обычно это 1)
        if (inputController.Controllers.Count >= 2)
        {
            baseGainX = inputController.Controllers[0].Input.Gain;
            baseGainY = inputController.Controllers[1].Input.Gain;
        }
    }

    void Update()
    {
        if (SettingsManager.Instance == null || inputController == null) return;

        float currentSensitivity = SettingsManager.Instance.Sensitivity;

        if (inputController.Controllers.Count >= 2)
        {
            // Умножаем базовую скорость на нашу сенсу
            inputController.Controllers[0].Input.Gain = baseGainX * currentSensitivity;
            inputController.Controllers[1].Input.Gain = baseGainY * currentSensitivity;
        }
    }
}