using UnityEngine;

public class StartGame : MonoBehaviour
{
    private void Start()
    {
        if(SoundManager.Instance != null)
        {
            SoundManager.Instance.StopAmbient();
            SoundManager.Instance.PlayAmbient();
        }
    }

    public void End()
    {
        SceneLoader.Instance.LoadScene("MainMenu");
    }
}
