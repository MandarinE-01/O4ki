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
    private bool speedEffectActive;
    private bool gravityEffectActive;
    private bool scaleEffectActive;
    private bool followZoomWasEnabled;
    private float originalFOV;
    private float originalBloomWeight;
    private float originalVignetteWeight;

    private void OnDisable()
    {
        StopAllCoroutines();
        speedRoutine = null;
        gravityRoutine = null;
        scaleRoutine = null;

        if (speedEffectActive)
        {
            if (cinemachineCamera != null)
                cinemachineCamera.Lens.FieldOfView = originalFOV;
            if (followZoom != null)
                followZoom.enabled = followZoomWasEnabled;
            speedEffectActive = false;
        }

        if (gravityEffectActive)
        {
            if (bloomVolume != null)
                bloomVolume.weight = originalBloomWeight;
            gravityEffectActive = false;
        }

        if (scaleEffectActive)
        {
            if (vignetteVolume != null)
                vignetteVolume.weight = originalVignetteWeight;
            scaleEffectActive = false;
        }
    }

    // 1. ЭФФЕКТ СКОРОСТИ
    public void StartSpeedEffect(float duration)
    {
        if (cinemachineCamera == null)
        {
            Debug.LogError("Не назначена Cinemachine Camera для эффекта скорости.", this);
            return;
        }

        if (!speedEffectActive)
        {
            originalFOV = normalFOV;
            followZoomWasEnabled = followZoom != null && followZoom.enabled;
            speedEffectActive = true;
        }

        if (speedRoutine != null) StopCoroutine(speedRoutine);
        if (followZoom != null) followZoom.enabled = false;
        speedRoutine = StartCoroutine(SpeedEffectRoutine(Mathf.Max(0f, duration)));
    }

    private IEnumerator SpeedEffectRoutine(float duration)
    {
        if (followZoom != null) followZoom.enabled = false;

        // Плавно расширяем FOV
        yield return StartCoroutine(ChangeFOVRoutine(speedFOV, fadeDuration));

        // Ждем действия эффекта
        yield return new WaitForSeconds(duration);

        // Плавно возвращаем исходный FOV
        yield return StartCoroutine(ChangeFOVRoutine(originalFOV, fadeDuration));

        if (followZoom != null) followZoom.enabled = followZoomWasEnabled;
        speedEffectActive = false;
        speedRoutine = null;
    }

    // 2. ЭФФЕКТ ГРАВИТАЦИИ (Плавный Bloom)
    public void StartGravityEffect(float duration)
    {
        if (bloomVolume == null)
        {
            Debug.LogError("Не назначен Volume Bloom для эффекта гравитации.", this);
            return;
        }

        if (!gravityEffectActive)
        {
            originalBloomWeight = bloomVolume.weight;
            gravityEffectActive = true;
        }

        if (gravityRoutine != null) StopCoroutine(gravityRoutine);
        gravityRoutine = StartCoroutine(GravityEffectRoutine(Mathf.Max(0f, duration)));
    }

    private IEnumerator GravityEffectRoutine(float duration)
    {
        yield return StartCoroutine(FadeVolumeRoutine(bloomVolume, 1f, fadeDuration));
        yield return new WaitForSeconds(duration);
        yield return StartCoroutine(FadeVolumeRoutine(bloomVolume, originalBloomWeight, fadeDuration));

        gravityEffectActive = false;
        gravityRoutine = null;
    }

    // 3. ЭФФЕКТ КАРЛИКОВОСТИ (Плавный Vignette)
    public void StartScaleEffect(float duration)
    {
        if (vignetteVolume == null)
        {
            Debug.LogError("Не назначен Volume Vignette для эффекта масштаба.", this);
            return;
        }

        if (!scaleEffectActive)
        {
            originalVignetteWeight = vignetteVolume.weight;
            scaleEffectActive = true;
        }

        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleEffectRoutine(Mathf.Max(0f, duration)));
    }

    private IEnumerator ScaleEffectRoutine(float duration)
    {
        yield return StartCoroutine(FadeVolumeRoutine(vignetteVolume, 1f, fadeDuration));
        yield return new WaitForSeconds(duration);
        yield return StartCoroutine(FadeVolumeRoutine(vignetteVolume, originalVignetteWeight, fadeDuration));

        scaleEffectActive = false;
        scaleRoutine = null;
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