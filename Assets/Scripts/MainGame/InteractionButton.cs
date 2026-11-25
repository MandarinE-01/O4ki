using UnityEngine;
using UnityEngine.Events;

public class InteractionButton : MonoBehaviour, IInteractable
{
    [SerializeField] private float holdDuration = 0f;
    [SerializeField] private Transform interactPoint;

    [SerializeField] private bool oneShot = false; //Один раз или  много?

    public UnityEvent onPressed;

    private bool _used = false;

    public Transform GetTransform()
    {
        if (interactPoint != null)
        {
            return interactPoint;
        }
        else
        {
            return transform;
        }
    }

    public float InteractionDuration => holdDuration;

    public bool CanInteract()
    {
        if (oneShot && _used) return false;
        return true;
    }

    public void OnInteractComplete(GameObject interactor)
    {
        _used = true;
        onPressed?.Invoke();
    }
}