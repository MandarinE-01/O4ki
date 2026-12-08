using UnityEngine;

public class StartGame : MonoBehaviour
{
    private void Start()
    {
        if(SoundManager.Instance != null)
        {
            SoundManager.Instance.StopAmbient();
            SoundManager.Instance.SetEffectGravity(false);
            SoundManager.Instance.SetEffectKarlikovost(false);
            SoundManager.Instance.SetEffectSpeed(false);
            SoundManager.Instance.StopAll();
            SoundManager.Instance.PlayAmbient();
        }
    }

    public void End()
    {
        SceneLoader.Instance.LoadScene("MainMenu");
    }
}
