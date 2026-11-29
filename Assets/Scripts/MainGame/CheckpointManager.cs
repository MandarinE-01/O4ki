using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static bool HasCheckpoint { get; private set; }
    public static Vector3 SpawnPosition { get; private set; }
    public static Quaternion SpawnRotation { get; private set; }
    public static void SaveCheckpoint(Vector3 position, Quaternion rotation)
    {
        SpawnPosition = position;
        SpawnRotation = rotation;
        HasCheckpoint = true;
        Debug.Log($"Чекпоинт сохранен в координатах: {position}");
    }
    public static void ClearCheckpoint()
    {
        HasCheckpoint = false;
        SpawnPosition = Vector3.zero;
        SpawnRotation = Quaternion.identity;
    }
}
