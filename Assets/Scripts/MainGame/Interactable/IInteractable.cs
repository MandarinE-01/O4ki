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

public sealed class MushroomProximityAnimation
{
    public enum EffectType
    {
        DwarfismPulse,
        SpeedShake,
        GravityLean
    }

    private sealed class MushroomTarget
    {
        public Transform Transform;
        public Vector3 OriginalScale;
        public Quaternion OriginalRotation;
        public Quaternion ShakeRotation;
        public float NextShakeTime;
    }

    private readonly MushroomTarget[] _targets;
    private readonly EffectType _effectType;
    private readonly float _effectDistance;
    private readonly float _maximumAngle;
    private readonly float _shakeInterval;
    private float _elapsed;

    public MushroomProximityAnimation(Transform mushroomRoot, EffectType effectType, float effectDistance, float maximumAngle, float shakeInterval = 0.12f)
    {
        _effectType = effectType;
        _effectDistance = Mathf.Max(0.1f, effectDistance);
        _maximumAngle = Mathf.Max(0f, maximumAngle);
        _shakeInterval = Mathf.Max(0.02f, shakeInterval);

        if (mushroomRoot == null)
        {
            _targets = System.Array.Empty<MushroomTarget>();
            return;
        }

        Transform[] children = mushroomRoot.GetComponentsInChildren<Transform>(true);
        var targets = new System.Collections.Generic.List<MushroomTarget>();
        foreach (Transform child in children)
        {
            if (child == mushroomRoot || !child.name.StartsWith("Bio", System.StringComparison.OrdinalIgnoreCase))
                continue;

            targets.Add(new MushroomTarget
            {
                Transform = child,
                OriginalScale = child.localScale,
                OriginalRotation = child.localRotation,
                ShakeRotation = child.localRotation,
                NextShakeTime = Random.Range(0f, _shakeInterval)
            });
        }

        _targets = targets.ToArray();
        if (_targets.Length == 0)
            Debug.LogWarning($"{mushroomRoot.name}: no child mushroom models named 'Bio...' were found; proximity animation is disabled.", mushroomRoot);
    }

    public void Update(Transform player, float deltaTime)
    {
        _elapsed += deltaTime;
        foreach (MushroomTarget target in _targets)
        {
            if (target.Transform == null)
                continue;

            float intensity = player == null
                ? 0f
                : 1f - Mathf.Clamp01(Vector3.Distance(player.position, target.Transform.position) / _effectDistance);

            switch (_effectType)
            {
                case EffectType.DwarfismPulse:
                    float pulse = 0.5f + 0.5f * Mathf.Sin(_elapsed * 2f * Mathf.PI * 1.5f);
                    float scaleMultiplier = Mathf.Lerp(1f, Mathf.Lerp(0.7f, 1.3f, pulse), intensity);
                    target.Transform.localScale = target.OriginalScale * scaleMultiplier;
                    break;

                case EffectType.SpeedShake:
                    if (_elapsed >= target.NextShakeTime)
                    {
                        target.ShakeRotation = target.OriginalRotation * Quaternion.Euler(
                            Random.Range(-_maximumAngle, _maximumAngle),
                            Random.Range(-_maximumAngle, _maximumAngle),
                            Random.Range(-_maximumAngle, _maximumAngle));
                        target.NextShakeTime = _elapsed + _shakeInterval * Random.Range(0.5f, 1.5f);
                    }

                    Quaternion shakeTarget = Quaternion.Slerp(target.OriginalRotation, target.ShakeRotation, intensity);
                    target.Transform.localRotation = Quaternion.Slerp(
                        target.Transform.localRotation, shakeTarget, 1f - Mathf.Exp(-18f * deltaTime));
                    break;

                case EffectType.GravityLean:
                    Vector3 directionToPlayer = player == null ? Vector3.zero : player.position - target.Transform.position;
                    if (target.Transform.parent != null)
                        directionToPlayer = target.Transform.parent.InverseTransformDirection(directionToPlayer);
                    directionToPlayer.y = 0f;

                    Quaternion lean = Quaternion.identity;
                    if (directionToPlayer.sqrMagnitude > 0.0001f)
                    {
                        Quaternion fullLean = Quaternion.FromToRotation(Vector3.up, directionToPlayer.normalized);
                        lean = Quaternion.RotateTowards(Quaternion.identity, fullLean, _maximumAngle * intensity);
                    }

                    target.Transform.localRotation = target.OriginalRotation * lean;
                    break;
            }
        }
    }

    public void Restore()
    {
        foreach (MushroomTarget target in _targets)
        {
            if (target.Transform == null)
                continue;

            target.Transform.localScale = target.OriginalScale;
            target.Transform.localRotation = target.OriginalRotation;
        }
    }
}
