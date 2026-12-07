using System.Collections;
using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [Header("Ссылки")]
    public Camera targetCamera;
    public GameObject mushroomVolume; // Сюда перетащим MushroomEffectsVolume

    [Header("Настройки FOV")]
    public float normalFOV = 60f;
    public float effectFOV = 80f; // Значение, которое установится СРАЗУ

    private Coroutine fovRoutine;

    // Этот метод мы будем вызывать при активации эффекта
    public void ActivateVisualEffects(float duration)
    {
        // Включаем Volume с Bloom/Vignette
        if (mushroomVolume != null) mushroomVolume.SetActive(true);

        // Запускаем эффект
        if (fovRoutine != null) StopCoroutine(fovRoutine);
        fovRoutine = StartCoroutine(FOVEffectRoutine(duration));
    }

    private IEnumerator FOVEffectRoutine(float duration)
    {
        // МГНОВЕННО меняем FOV
        targetCamera.fieldOfView = effectFOV;

        // Ждем, пока действует эффект (гриб)
        yield return new WaitForSeconds(duration);

        // МГНОВЕННО возвращаем FOV обратно (если хочешь плавно, скажи, сделаем)
        targetCamera.fieldOfView = normalFOV;

        // Выключаем Volume
        if (mushroomVolume != null) mushroomVolume.SetActive(false);
    }
}