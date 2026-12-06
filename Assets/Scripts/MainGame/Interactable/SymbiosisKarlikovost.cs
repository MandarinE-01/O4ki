using System.Collections;
using UnityEngine;

public class SymbiosisKarlikovost : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;
    [SerializeField] private GameObject animationObject;

    [SerializeField] private float scaleMnozitel = 0.5f;
    [SerializeField] private float effectDuration = 10f;
    [SerializeField] private float holdDuration = 3f;
    [SerializeField] private float animationDuration = 0.4f;

    bool completed = false;
    MovementScript _subscribedMovement;
    private GameObject _animationTarget;
    private Vector3 _animationOriginalScale;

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

    public float InteractionDuration => holdDuration;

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
            movement.ApplyScaleEffect(scaleMnozitel, effectDuration);
            if (SoundManager.Instance != null)
                SoundManager.Instance.SetEffectKarlikovost(1f);
            _animationTarget = animationObject != null ? animationObject : objectFlora.gameObject;
            _animationOriginalScale = _animationTarget.transform.localScale;
            StartCoroutine(SymbiosisAnimation.SquashAndDisappear(_animationTarget, animationDuration));
            Debug.Log($"Карликовость: на {effectDuration}с");
        }
    }

    private void Subscribe(MovementScript movement)
    {
        Unsubscribe();
        _subscribedMovement = movement;
        _subscribedMovement.OnScaleEffectEnded += HandleEffectEnded;
    }

    private void Unsubscribe()
    {
        if (_subscribedMovement != null)
        {
            _subscribedMovement.OnScaleEffectEnded -= HandleEffectEnded;
            _subscribedMovement = null;
        }
    }

    private void HandleEffectEnded()
    {
        if (SoundManager.Instance != null)
            SoundManager.Instance.SetEffectKarlikovost(0f);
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
        Unsubscribe();
    }
}
