using UnityEngine;
using UnityEngine.Events;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private Transform respawnPoint; //Куда должен перемещаться игрок

    public UnityEvent onCheckpointActivated;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            Transform targetPoint = respawnPoint != null ? respawnPoint : transform;

            CheckpointManager.SaveCheckpoint(targetPoint.position, targetPoint.rotation);

            onCheckpointActivated?.Invoke();
        }
    }
}
