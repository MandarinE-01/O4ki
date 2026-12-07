using System.Collections;
using Unity.VisualScripting;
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

    [Header("Wind")]
    [SerializeField] private AK.Wwise.Event _windPlayEvent;
    [SerializeField] private AK.Wwise.Event _windStopEvent;
    [SerializeField] private AK.Wwise.RTPC _fallSpeedRtpc;

    [Header("Levels")]
    [SerializeField] private AK.Wwise.Event _buttonPlay;
    [SerializeField] private AK.Wwise.Event _doorPlay;
    [SerializeField] private AK.Wwise.Event _plateUpPlay;
    [SerializeField] private AK.Wwise.Event _plateDownPlay;

    [Header("Timeline")]
    [SerializeField] private AK.Wwise.Event _timelinePause;
    [SerializeField] private AK.Wwise.Event _timelineResume;

    [Header("Symbiosis Effects")]
    [SerializeField] private AK.Wwise.RTPC _symbiosisGravityEffect;
    [SerializeField] private AK.Wwise.RTPC _symbiosisSpeedEffect;
    [SerializeField] private AK.Wwise.RTPC _symbiosisKarlikovostEffect;

    [Header("Platforms")]
    [SerializeField] private AK.Wwise.Event _platformMoveEvent;
    [SerializeField] private AK.Wwise.Event _platformStopEvent;
    [SerializeField] private AK.Wwise.Event _ShakeStartEvent;
    [SerializeField] private AK.Wwise.Event _ShakeStopEvent;
    [SerializeField] private AK.Wwise.Event _DropPlatformEvent;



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

    public void PlayDie(GameObject source)
    {
        _deathEvent.Post(source);
    }

    public void StartSymbiosis(GameObject source)
    {
        _symbiosisLoopEvent.Post(source);
    }

    public void StopSymbiosis(GameObject source)
    {
        _symbiosisStopEvent.Post(source);
    }
    public void SuccesfulSymbiosis(GameObject source)
    {
        _symbiosisSuccesfulEvent.Post(source);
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

    public void PlayButton(GameObject source)
    {
        _buttonPlay.Post(source);
    }
    public void PlayDoor(GameObject source)
    {
        _doorPlay.Post(source);
    }
    public void PlayPlateUp(GameObject source)
    {
        _plateUpPlay.Post(source);
    }
    public void PlayPlateDown(GameObject source)
    {
        _plateDownPlay.Post(source);
    }

    public void PlayJumpUp(GameObject source)
    {
        _jumpUpEvent.Post(source);
    }
    public void PlayJumpDown(GameObject source)
    {
        _jumpDownEvent.Post(source);
    }
    public void PlayWind(GameObject source)
    {
        _windPlayEvent.Post(source);
    }

    public void StopWind(GameObject source)
    {
        _windStopEvent.Post(source);
    }

    public void SetFallSpeed(float speed)
    {
        _fallSpeedRtpc.SetGlobalValue(speed);
    }

    public void TimelineStop()
    {
        _timelinePause.Post(gameObject);
    }
    public void TimelineResume()
    {
        _timelineResume.Post(gameObject);
    }

    public void SetEffectSpeed(bool boolean, float speed = 0.5f)
    {
        if(boolean)
            ChangeValue(_symbiosisSpeedEffect.GetGlobalValue(), 600f, speed, _symbiosisGravityEffect);
        else
            ChangeValue(_symbiosisSpeedEffect.GetGlobalValue(), 600f, speed, _symbiosisGravityEffect);
    }
    public void SetEffectGravity(bool boolean, float speed = 0.5f)
    {
        if (boolean)
            ChangeValue(_symbiosisGravityEffect.GetGlobalValue(), 0f, speed, _symbiosisGravityEffect);
        else
            ChangeValue(_symbiosisGravityEffect.GetGlobalValue(), -96f, speed, _symbiosisGravityEffect);
    }
    public void SetEffectKarlikovost(bool boolean, float speed = 0.5f)
    {
        if (boolean)
            ChangeValue(_symbiosisKarlikovostEffect.GetGlobalValue(), 100f, speed, _symbiosisGravityEffect);
        else
            ChangeValue(_symbiosisKarlikovostEffect.GetGlobalValue(), 0f, speed, _symbiosisGravityEffect);
    }
    public void platformStartMove(GameObject source)
    {
        _platformMoveEvent.Post(source);
    }
    public void platformStopMove(GameObject source)
    {
        _platformStopEvent.Post(source);
    }
    public void platformShakeStart(GameObject source)
    {
        _ShakeStartEvent.Post(source);
    }
    public void platformShakeStop(GameObject source)
    {
        _ShakeStopEvent.Post(source);
    }
    public void platformDrop(GameObject source)
    {
        _DropPlatformEvent.Post(source);
    }

    IEnumerator ChangeValue(float from, float to, float duration, AK.Wwise.RTPC rtpc)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            float value = Mathf.Lerp(from, to, t / duration);
            rtpc.SetGlobalValue(value);
            yield return null;
        }
        rtpc.SetGlobalValue(to);
    }
}