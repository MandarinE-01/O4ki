using UnityEngine;

public interface IInteractable
{
    Transform GetTransform();

    float InteractionDuration { get; }

    bool CanInteract();

    void OnInteractComplete(GameObject interactor);
}
