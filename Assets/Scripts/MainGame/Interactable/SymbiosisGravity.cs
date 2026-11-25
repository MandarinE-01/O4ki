using UnityEngine;

public class SymbiosisGravity : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;

    [SerializeField] private float floatGravity = -4f; // медленная гравитация
    [SerializeField] private float fastFallGravity = -20f; // если улетел высоко
    [SerializeField] private float heightLimit = 3f; // на сколько метров вверх пускаем т.е после чего игрок летит резко вниз
    [SerializeField] private float effectDuration = 5f; // Длительность
    [SerializeField] private float holdDuration = 3f; // скок держвать

    bool completed = false;
    private MovementScript _subscribedMovement;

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

    public float InteractionDuration => holdDuration;

    public bool CanInteract()
    {
        return !completed && objectFlora != null;
    }

    public void OnInteractComplete(GameObject interactor)
    {
        completed = true;

        if (interactor.TryGetComponent<MovementScript>(out var movement))
        {
            Subscribe(movement);
            movement.ApplyGravityEffect(
                floatGravity, fastFallGravity, heightLimit, effectDuration);
            Debug.Log($"Флора невесомости: гравитация {floatGravity} на {effectDuration}с");
        }
    }

    private void Subscribe(MovementScript movement)
    {
        Unsubscribe();
        _subscribedMovement = movement;
        _subscribedMovement.OnGravityEffectEnded += HandleEffectEnded;
    }

    private void Unsubscribe()
    {
        if (_subscribedMovement != null)
        {
            _subscribedMovement.OnGravityEffectEnded -= HandleEffectEnded;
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
