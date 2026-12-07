using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private Transform checkpointPoint;

    public void SaveCheckpoint()
    {
        Transform point = checkpointPoint != null ? checkpointPoint : transform;
        CheckpointData.SaveCheckpoint(point.position, point.rotation);
    }

    public void ClearCheckpoint()
    {
        CheckpointData.ClearCheckpoint();
    }
}

public static class CheckpointData
{
    private const float CheckpointPositionTolerance = 0.01f;

    public static bool SaveCheckpoint(Vector3 position, Quaternion rotation)
    {
        string activeSceneName = SceneManager.GetActiveScene().name;
        if (HasSavedGame() &&
            GetSavedSceneName() == activeSceneName &&
            (GetSpawnPosition() - position).sqrMagnitude <= CheckpointPositionTolerance * CheckpointPositionTolerance)
        {
            return false;
        }

        PlayerPrefs.SetFloat("SpawnX", position.x);
        PlayerPrefs.SetFloat("SpawnY", position.y);
        PlayerPrefs.SetFloat("SpawnZ", position.z);
        PlayerPrefs.SetString("SavedScene", activeSceneName);
        PlayerPrefs.Save();
        Debug.Log($"Чекпоинт сохранен в координатах: {position}");
        return true;
    }
    public static void ClearCheckpoint()
    {
        PlayerPrefs.DeleteKey("SpawnX");
        PlayerPrefs.DeleteKey("SpawnY");
        PlayerPrefs.DeleteKey("SpawnZ");
        PlayerPrefs.DeleteKey("SavedScene");
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public static bool HasSavedGame()
    {
        return PlayerPrefs.HasKey("SavedScene");
    }

    public static string GetSavedSceneName()
    {
        return PlayerPrefs.GetString("SavedScene", "");
    }

    public static Vector3 GetSpawnPosition()
    {
        return new Vector3(
            PlayerPrefs.GetFloat("SpawnX", 0f),
            PlayerPrefs.GetFloat("SpawnY", 0f),
            PlayerPrefs.GetFloat("SpawnZ", 0f)
        );
    }
}
