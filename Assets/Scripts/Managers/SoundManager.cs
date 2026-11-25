using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AK.Wwise.Event soundEvent;

    private void Awake()
    {
        Instance ??= this;
    }

    private void Start()
    {
        DontDestroyOnLoad(this);
    }

    public void PlayEvent(string eventName, GameObject source)
    {
        AkUnitySoundEngine.PostEvent(eventName, source);
    }

    public void StopAllSounds() => AkUnitySoundEngine.StopAll();

    public void PlayUIButtonSound() => soundEvent.Post(gameObject);

}
