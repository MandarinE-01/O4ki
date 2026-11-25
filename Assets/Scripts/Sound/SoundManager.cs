using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Player")]
    [SerializeField] private AK.Wwise.Event _footstepEvent;
    [SerializeField] private AK.Wwise.Event _jumpUpEvent;
    [SerializeField] private AK.Wwise.Event _jumpDownEvent;
    [SerializeField] private AK.Wwise.Event _deathEvent;

    [Header("Symbiosis")]
    [SerializeField] private AK.Wwise.Event _symbiosisLoopEvent;
    [SerializeField] private AK.Wwise.Event _symbiosisStopEvent;
    [SerializeField] private AK.Wwise.Event _symbiosisSuccesfulEvent;
    [SerializeField] private AK.Wwise.State _symbiosisState;
    [SerializeField] private AK.Wwise.State _normalState;

    [Header("Music")]
    [SerializeField] private AK.Wwise.Event _menuMusicPlayEvent;
    [SerializeField] private AK.Wwise.Event _menuMusicStopEvent;

    [SerializeField] private AK.Wwise.Event _ambientPlayEvent;
    [SerializeField] private AK.Wwise.Event _ambientStopEvent;

    [Header("UI")]
    [SerializeField] private AK.Wwise.Event _uiButton;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayFootstep(GameObject source)
    {
        _footstepEvent.Post(source);
    }

    public void PlayDeath()
    {
        _deathEvent.Post(gameObject);
    }

    public void StartSymbiosis(GameObject source)
    {
        _symbiosisLoopEvent.Post(source);
        //_symbiosisState.SetValue();
    }

    public void StopSymbiosis(GameObject source)
    {
        _symbiosisStopEvent.Post(source);
        //_normalState.SetValue();
    }
    public void SuccesfulSymbiosis(GameObject source)
    {
        _symbiosisSuccesfulEvent.Post(source);
        //_normalState.SetValue();
    }

    public void PlayMenuMusic()
    {
        _menuMusicPlayEvent.Post(gameObject);
    }

    public void StopMenuMusic()
    {
        _menuMusicStopEvent.Post(gameObject);
    }
    public void PlayAmbient()
    {
        _ambientPlayEvent.Post(gameObject);
    }

    public void StopAmbient()
    {
        _ambientStopEvent.Post(gameObject);
    }

    public void PlayUIButtonSound()
    {
        _uiButton.Post(gameObject);
    }

    public void PlayJumpUp(GameObject source)
    {
        _jumpUpEvent.Post(source);
    }
    public void PlayJumpDown(GameObject source)
    {
        _jumpDownEvent.Post(source);
    }
}