using UnityEngine;

public class StartGame : MonoBehaviour
{
    private void Start()
    {
        if(SoundManager.Instance != null)
            SoundManager.Instance.PlayAmbient();
    }
}
