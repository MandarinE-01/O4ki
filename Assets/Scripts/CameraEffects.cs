using System.Collections;
using UnityEngine;
using Unity.Cinemachine; // Для Cinemachine 3.x в Unity 6

public class CameraEffects : MonoBehaviour
{
    [Header("Ссылки на камеру")]
    public CinemachineCamera cinemachineCamera; // Сюда перетащить FreeLook Camera
    public CinemachineFollowZoom followZoom;    // Сюда перетащить компонент Cinemachine Follow Zoom (с той же камеры)

    [Header("Volume Эффекты")]
    public GameObject bloomVolume;              // Volume с Bloom (для гравитации)
    public GameObject vignetteVolume;           // Volume с Vignette (для карликовости)

    [Header("Настройки FOV")]
    public float normalFOV = 71f;               // Твой стандартный FOV (по скриншоту 71)
    public float speedFOV = 85f;                // FOV при ускорении (поставь побольше, например 85 или 90)

    // Корутины, чтобы эффекты не перебивали друг друга
    private Coroutine speedRoutine;
    private Coroutine gravityRoutine;
    private Coroutine scaleRoutine;

    // 1. ЭФФЕКТ СКОРОСТИ (Меняет FOV)
    public void StartSpeedEffect(float duration)
    {
        if (speedRoutine != null) StopCoroutine(speedRoutine);
        speedRoutine = StartCoroutine(SpeedEffectRoutine(duration));
    }

    private IEnumerator SpeedEffectRoutine(float duration)
    {
        // Отключаем зум, чтобы он не сбрасывал наш FOV
        if (followZoom != null) followZoom.enabled = false;

        SetFOV(speedFOV); // Мгновенно расширяем обзор

        yield return new WaitForSeconds(duration);

        SetFOV(normalFOV); // Мгновенно возвращаем обратно

        // Включаем зум обратно
        if (followZoom != null) followZoom.enabled = true;
    }

    // 2. ЭФФЕКТ ГРАВИТАЦИИ (Включает Bloom)
    public void StartGravityEffect(float duration)
    {
        if (gravityRoutine != null) StopCoroutine(gravityRoutine);
        gravityRoutine = StartCoroutine(GravityEffectRoutine(duration));
    }

    private IEnumerator GravityEffectRoutine(float duration)
    {
        if (bloomVolume != null) bloomVolume.SetActive(true);
        yield return new WaitForSeconds(duration);
        if (bloomVolume != null) bloomVolume.SetActive(false);
    }

    // 3. ЭФФЕКТ КАРЛИКОВОСТИ (Включает Vignette)
    public void StartScaleEffect(float duration)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleEffectRoutine(duration));
    }

    private IEnumerator ScaleEffectRoutine(float duration)
    {
        if (vignetteVolume != null) vignetteVolume.SetActive(true);
        yield return new WaitForSeconds(duration);
        if (vignetteVolume != null) vignetteVolume.SetActive(false);
    }

    // Вспомогательный метод для изменения FOV
    private void SetFOV(float newFOV)
    {
        if (cinemachineCamera != null)
        {
            cinemachineCamera.Lens.FieldOfView = newFOV;
        }
    }
}