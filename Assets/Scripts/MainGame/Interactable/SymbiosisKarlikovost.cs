using UnityEngine;

public class SymbiosisKarlikovost : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;

    [SerializeField] private float scaleMnozitel = 0.5f;
    [SerializeField] private float effectDuration = 10f;
    [SerializeField] private float holdDuration = 3f;

    bool completed = false;
    MovementScript _subscribedMovement;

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

    public bool CanInteract() => !completed && objectFlora != null;

    public void OnInteractComplete(GameObject interactor)
    {
        completed = true;

        if (SoundManager.Instance != null)
            SoundManager.Instance.SuccesfulSymbiosis(gameObject);

        if (interactor.TryGetComponent<MovementScript>(out var movement))
        {
            Subscribe(movement);
            movement.ApplyScaleEffect(scaleMnozitel, effectDuration);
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
        completed = false;
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }
}
