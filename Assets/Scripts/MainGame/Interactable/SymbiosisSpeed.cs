using System.Collections;
using UnityEngine;

public class SymbiosisSpeed : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;
    [SerializeField] private GameObject animationObject;
    [SerializeField] private float speedMnozitel = 2f;
    [SerializeField] private float speedDuration = 5f;
    [SerializeField] private float duration = 3f;
    [SerializeField] private float animationDuration = 0.4f;
    [SerializeField, Min(0.1f)] private float mushroomEffectDistance = 6f;
    [SerializeField, Range(0f, 90f)] private float maximumMushroomShakeAngle = 12f;
    [SerializeField, Min(0.02f)] private float mushroomShakeInterval = 0.12f;

    private MushroomProximityAnimation _mushroomAnimation;
    bool completed = false; 
    MovementScript _subscribedMovement;
    private GameObject _animationTarget;
    private Vector3 _animationOriginalScale;

    private void Start()
    {
        Transform mushroomRoot = animationObject != null ? animationObject.transform : objectFlora;
        _mushroomAnimation = new MushroomProximityAnimation(
            mushroomRoot, MushroomProximityAnimation.EffectType.SpeedShake,
            mushroomEffectDistance, maximumMushroomShakeAngle, mushroomShakeInterval);
    }

    private void Update()
    {
        Transform player = MovementScript.Instance != null ? MovementScript.Instance.transform : null;
        _mushroomAnimation?.Update(player, Time.deltaTime);
    }

    public Transform GetTransform()
    {
        if (objectFlora != null) 
        {
            return objectFlora;
        }
        else 
        {
            return transform;
        }
    }

    public float InteractionDuration => duration;

    public bool CanInteract()
    {
        bool animationTargetActive = animationObject == null || animationObject.activeInHierarchy;
        return !completed && objectFlora != null && objectFlora.gameObject.activeInHierarchy && animationTargetActive;
    }

    public void OnInteractComplete(GameObject interactor)
    {
        completed = true;

        if (SoundManager.Instance != null)
            SoundManager.Instance.SuccesfulSymbiosis(gameObject);

        if (interactor.TryGetComponent<MovementScript>(out var movement))
        {
            Subscribe(movement);
            movement.ApplySpeedMnozitel(speedMnozitel, speedDuration);
            if (SoundManager.Instance != null)
                SoundManager.Instance.SetEffectSpeed(true);
            _animationTarget = animationObject != null ? animationObject : objectFlora.gameObject;
            _animationOriginalScale = _animationTarget.transform.localScale;
            StartCoroutine(SymbiosisAnimation.SquashAndDisappear(_animationTarget, animationDuration));
            Debug.Log($"Флора использована. Скорость: {movement.speed}");
        }
    }

    private void Subscribe(MovementScript movement)
    {
        Unsubscribe();
        _subscribedMovement = movement;
        _subscribedMovement.OnSpeedEffectEnded += HandleEffectEnded;
    }

    private void Unsubscribe()
    {
        if (_subscribedMovement != null)
        {
            _subscribedMovement.OnSpeedEffectEnded -= HandleEffectEnded;
            _subscribedMovement = null;
        }
    }

    private void HandleEffectEnded()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SetEffectSpeed(false);
        StartCoroutine(RestoreAnimation());
    }

    private IEnumerator RestoreAnimation()
    {
        yield return SymbiosisAnimation.RestoreFromSquash(_animationTarget, _animationOriginalScale, animationDuration);
        _animationTarget = null;
        completed = false;
        Unsubscribe();
    }

    private void OnDestroy()
    {
        _mushroomAnimation?.Restore();
        Unsubscribe();
    }
}
