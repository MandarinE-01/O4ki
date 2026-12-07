using System.Collections;
using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.Rendering; // Обязательно для работы с Volume

public class CameraEffects : MonoBehaviour
{
    [Header("Ссылки на камеру")]
    public CinemachineCamera cinemachineCamera;
    public CinemachineFollowZoom followZoom;

    [Header("Volume Эффекты (перетащить компоненты Volume, а не GameObject!)")]
    public Volume bloomVolume;              // Компонент Volume для Bloom
    public Volume vignetteVolume;           // Компонент Volume для Vignette

    [Header("Настройки FOV")]
    public float normalFOV = 71f;
    public float speedFOV = 85f;

    [Header("Настройки плавности")]
    public float fadeDuration = 0.5f; // За сколько секунд эффект появляется и исчезает

    private Coroutine speedRoutine;
    private Coroutine gravityRoutine;
    private Coroutine scaleRoutine;

    // 1. ЭФФЕКТ СКОРОСТИ
    public void StartSpeedEffect(float duration)
    {
        if (speedRoutine != null) StopCoroutine(speedRoutine);
        speedRoutine = StartCoroutine(SpeedEffectRoutine(duration));
    }

    private IEnumerator SpeedEffectRoutine(float duration)
    {
        if (followZoom != null) followZoom.enabled = false;

        // Плавно расширяем FOV
        yield return StartCoroutine(ChangeFOVRoutine(speedFOV, fadeDuration));

        // Ждем действия эффекта
        yield return new WaitForSeconds(duration);

        // Плавно возвращаем FOV
        yield return StartCoroutine(ChangeFOVRoutine(normalFOV, fadeDuration));

        if (followZoom != null) followZoom.enabled = true;
    }

    // 2. ЭФФЕКТ ГРАВИТАЦИИ (Плавный Bloom)
    public void StartGravityEffect(float duration)
    {
        if (gravityRoutine != null) StopCoroutine(gravityRoutine);
        gravityRoutine = StartCoroutine(GravityEffectRoutine(duration));
    }

    private IEnumerator GravityEffectRoutine(float duration)
    {
        // Плавно включаем Bloom (weight от 0 до 1)
        yield return StartCoroutine(FadeVolumeRoutine(bloomVolume, 1f, fadeDuration));

        yield return new WaitForSeconds(duration);

        // Плавно выключаем Bloom (weight от 1 до 0)
        yield return StartCoroutine(FadeVolumeRoutine(bloomVolume, 0f, fadeDuration));
    }

    // 3. ЭФФЕКТ КАРЛИКОВОСТИ (Плавный Vignette)
    public void StartScaleEffect(float duration)
    {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleEffectRoutine(duration));
    }

    private IEnumerator ScaleEffectRoutine(float duration)
    {
        yield return StartCoroutine(FadeVolumeRoutine(vignetteVolume, 1f, fadeDuration));
        yield return new WaitForSeconds(duration);
        yield return StartCoroutine(FadeVolumeRoutine(vignetteVolume, 0f, fadeDuration));
    }

    // --- ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ДЛЯ ПЛАВНОСТИ ---

    // Плавное изменение FOV
    private IEnumerator ChangeFOVRoutine(float targetFov, float time)
    {
        if (cinemachineCamera == null) yield break;

        float startFov = cinemachineCamera.Lens.FieldOfView;
        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / time;

            cinemachineCamera.Lens.FieldOfView = Mathf.Lerp(startFov, targetFov, t);
            yield return null;
        }
        cinemachineCamera.Lens.FieldOfView = targetFov; // Фиксируем точное значение в конце
    }

    // Плавное изменение веса Volume
    private IEnumerator FadeVolumeRoutine(Volume volume, float targetWeight, float time)
    {
        if (volume == null) yield break;

        float startWeight = volume.weight;
        float elapsed = 0f;

        while (elapsed < time)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / time;

            volume.weight = Mathf.Lerp(startWeight, targetWeight, t);
            yield return null;
        }
        volume.weight = targetWeight; // Фиксируем точное значение в конце
    }
}