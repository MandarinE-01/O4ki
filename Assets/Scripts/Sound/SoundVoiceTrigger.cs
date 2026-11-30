using UnityEngine;

public class SoundVoiceTrigger : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event _voice;

    public void Play()
    {
        _voice.Post(gameObject);
    }
}
