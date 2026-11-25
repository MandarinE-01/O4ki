using UnityEngine;

public class SymbiosisSpeed : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;
    [SerializeField] private float speedMnozitel = 2f;
    [SerializeField] private float speedDuration = 5f;
    [SerializeField] private float duration = 3f;

    bool completed = false; 
    MovementScript _subscribedMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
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
        return !completed && objectFlora != null;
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
        completed = false;
        Unsubscribe();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }
}
