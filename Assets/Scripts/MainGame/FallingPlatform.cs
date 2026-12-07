using UnityEngine;
using UnityEngine.Events;
using System.Collections;
public class FallingPlatform : MonoBehaviour
{
    [SerializeField] private Transform platformMesh;

    [SerializeField] private float shakeTime = 0.6f;
    [SerializeField] private float fallTime = 0.4f;
    [SerializeField] private float stayDownTime = 2f;
    [SerializeField] private float riseTime = 1.5f;
    [SerializeField] private float cooldownAfterRise = 0.3f;

    [SerializeField] private float fallDistance = 8f;
    [SerializeField] private float shakeAmplitude = 0.05f;

    public UnityEvent onShake;
    public UnityEvent onFall;
    public UnityEvent onLand;
    public UnityEvent onRiseStart;
    public UnityEvent onReady;

    private Vector3 _startPos;
    private Vector3 _downPos;
    private bool _isCycling = false;
    private bool _playerInZone = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (platformMesh == null)
        {
            enabled = false;
            return;
        }

        _startPos = platformMesh.position;
        _downPos = _startPos + Vector3.down * fallDistance;

        var col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInZone = true;
        if (!_isCycling) StartCoroutine(FallCycle());
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        _playerInZone = false;
    }

    private IEnumerator FallCycle()
    {
        _isCycling = true;

        if (shakeTime > 0f)
        {
            onShake?.Invoke();
            if (SoundManager.Instance != null)
                SoundManager.Instance.platformShakeStart(gameObject);

            float elapsed = 0f;
            while (elapsed < shakeTime)
            {
                elapsed += Time.deltaTime;
                platformMesh.position = _startPos + new Vector3(
                    Random.Range(-shakeAmplitude, shakeAmplitude), 0f,
                    Random.Range(-shakeAmplitude, shakeAmplitude));
                yield return null;
            }
            platformMesh.position = _startPos;
            if (SoundManager.Instance != null)
                SoundManager.Instance.platformShakeStop(gameObject);
        }

        onFall?.Invoke();
        if (SoundManager.Instance != null)
            SoundManager.Instance.platformDrop(gameObject);
        yield return StartCoroutine(MoveTo(_startPos, _downPos, fallTime, true));

        onLand?.Invoke();
        yield return new WaitForSeconds(stayDownTime);

        onRiseStart?.Invoke();
        yield return StartCoroutine(MoveTo(_downPos, _startPos, riseTime, false));

        onReady?.Invoke();
        yield return new WaitForSeconds(cooldownAfterRise);

        _isCycling = false;

        if (_playerInZone) StartCoroutine(FallCycle());
    }

    private IEnumerator MoveTo(Vector3 from, Vector3 to, float duration, bool easeIn)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            float eased = easeIn ? t * t : Mathf.SmoothStep(0f, 1f, t);
            platformMesh.position = Vector3.Lerp(from, to, eased);
            yield return null;
        }
        platformMesh.position = to;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
