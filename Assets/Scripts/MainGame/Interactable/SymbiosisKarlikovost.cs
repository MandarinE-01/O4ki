using UnityEngine;

public class SymbiosisKarlikovost : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform objectFlora;

    [SerializeField] private float scaleMnozitel = 0.5f;
    [SerializeField] private float effectDuration = 10f;
    [SerializeField] private float holdDuration = 3f;

    bool completed = false;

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

        if (interactor.TryGetComponent<MovementScript>(out var movement))
        {
            movement.ApplyScaleEffect(scaleMnozitel, effectDuration);
            Debug.Log($"Карликовость: на {effectDuration}с");
        }
    }
}
