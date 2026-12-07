using UnityEngine;
using UnityEngine.Events;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private Transform respawnPoint; //Куда должен перемещаться игрок

    public UnityEvent onCheckpointActivated;

    private bool _hasBeenTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasBeenTriggered || !other.CompareTag(playerTag))
        {
            return;
        }

        _hasBeenTriggered = true;
        Transform targetPoint = respawnPoint != null ? respawnPoint : transform;

        if (CheckpointData.SaveCheckpoint(targetPoint.position, targetPoint.rotation))
        {
            onCheckpointActivated?.Invoke();
        }
    }
}
