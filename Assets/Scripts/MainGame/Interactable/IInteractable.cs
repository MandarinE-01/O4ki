using System.Collections;
using UnityEngine;

public interface IInteractable
{
    Transform GetTransform();

    float InteractionDuration { get; }

    bool CanInteract();

    void OnInteractComplete(GameObject interactor);
}

public static class SymbiosisAnimation
{
    public static IEnumerator SquashAndDisappear(GameObject target, float duration)
    {
        if (target == null)
            yield break;

        duration = Mathf.Max(duration, 0.01f);
        Transform targetTransform = target.transform;
        Vector3 initialScale = targetTransform.localScale;
        Vector3 squashScale = new Vector3(initialScale.x, 0f, initialScale.z);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = t * t * (2.70158f * t - 1.70158f);
            targetTransform.localScale = Vector3.LerpUnclamped(initialScale, squashScale, easedT);
            yield return null;
        }

        targetTransform.localScale = squashScale;
        target.SetActive(false);
    }

    public static IEnumerator RestoreFromSquash(GameObject target, Vector3 originalScale, float duration)
    {
        if (target == null)
            yield break;

        duration = Mathf.Max(duration, 0.01f);
        Transform targetTransform = target.transform;
        Vector3 squashScale = new Vector3(originalScale.x, 0f, originalScale.z);
        targetTransform.localScale = squashScale;
        target.SetActive(true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float easedT = 1f + 2.70158f * Mathf.Pow(t - 1f, 3f) + 1.70158f * Mathf.Pow(t - 1f, 2f);
            targetTransform.localScale = Vector3.LerpUnclamped(squashScale, originalScale, easedT);
            yield return null;
        }

        targetTransform.localScale = originalScale;
    }
}
