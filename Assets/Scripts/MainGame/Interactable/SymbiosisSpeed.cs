using UnityEngine;

public class SymbiosisSpeed : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;
    [SerializeField] private float speedMnozitel = 2f;
    [SerializeField] private float speedDuration = 5f;
    [SerializeField] private float duration = 3f;

    bool completed = false;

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

        if (interactor.TryGetComponent<MovementScript>(out var movement))
        {
            movement.ApplySpeedMnozitel(speedMnozitel, speedDuration);
            Debug.Log($"Флора использована. Скорость: {movement.speed}");
        }
    }
}
