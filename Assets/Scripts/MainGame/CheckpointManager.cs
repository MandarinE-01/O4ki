using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager
{
    //public static bool HasCheckpoint { get; private set; }
    //public static Vector3 SpawnPosition { get; private set; }
    //public static Quaternion SpawnRotation { get; private set; }
    public static void SaveCheckpoint(Vector3 position, Quaternion rotation)
    {
        PlayerPrefs.SetFloat("SpawnX", position.x);
        PlayerPrefs.SetFloat("SpawnY", position.y);
        PlayerPrefs.SetFloat("SpawnZ", position.z);
        PlayerPrefs.SetString("SavedScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.Save();
        Debug.Log($"Чекпоинт сохранен в координатах: {position}");
    }
    public static void ClearCheckpoint()
    {
        PlayerPrefs.DeleteKey("SpawnX");
        PlayerPrefs.DeleteKey("SpawnY");
        PlayerPrefs.DeleteKey("SpawnZ");
        PlayerPrefs.DeleteKey("SavedScene");
        //PlayerPrefs.DeleteAll();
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
