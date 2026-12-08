using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class SecurityCameraFollow : MonoBehaviour
{
    [SerializeField] private Light pointlight;

    [Header("Target")]
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.5f, 0f);

    [Header("Performance")]
    [Tooltip("Как часто камера пересчитывает направление на игрока (сек). 0.15–0.3 достаточно.")]
    [SerializeField, Min(0.05f)] private float updateInterval = 0.2f;

    [Tooltip("Максимальная дистанция реакции камеры (0 = без ограничений).")]
    [SerializeField] private float maxDetectionDistance = 25f;

    [Tooltip("Порог смещения игрока (м), после которого обновляется поворот.")]
    [SerializeField, Min(0f)] private float movementThreshold = 0.15f;

    [Header("Rotation")]
    [Tooltip("Скорость доворота, град/сек. 0 = мгновенный поворот (для 'строгого' наблюдения).")]
    [SerializeField, Min(0f)] private float rotationSpeed = 90f;

    private Transform _target;
    private Vector3 _lastTargetPosition;
    private Quaternion _targetRotation;
    private float _sqrMaxDetectionDistance;
    private Coroutine _trackingRoutine;
    private WaitForSeconds _wait;
    

    // Быстрая проверка для внешних систем (например, звук тревоги)
    public bool HasTarget => _target != null;

    private void Awake()
    {
        _sqrMaxDetectionDistance = maxDetectionDistance > 0f
            ? maxDetectionDistance * maxDetectionDistance
            : float.MaxValue;

        // Кэшируем WaitForSeconds — без аллокаций в куче на каждом цикле
        _wait = new WaitForSeconds(updateInterval);
        _targetRotation = transform.rotation;
    }

    private void Start()
    {
        StartCoroutine(LightRoutine());
        TryFindPlayer();
        StartTracking();
    }

    private void OnDisable()
    {
        StopTracking();
    }

    public void SetTrackingEnabled(bool enabled)
    {
        if (enabled) StartTracking();
        else StopTracking();
    }

    private void StartTracking()
    {
        if (_trackingRoutine != null) return;
        _trackingRoutine = StartCoroutine(TrackRoutine());
    }

    private void StopTracking()
    {
        if (_trackingRoutine != null)
        {
            StopCoroutine(_trackingRoutine);
            _trackingRoutine = null;
        }
    }

    private void TryFindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
        {
            _target = playerObj.transform;
            _lastTargetPosition = _target.position;
        }
    }

    private IEnumerator TrackRoutine()
    {
        while (true)
        {
            yield return _wait;

            if (_target == null)
            {
                Debug.Log("find " + gameObject.GetEntityId());
                TryFindPlayer();
                if (_target == null) continue;
            }
            Debug.Log("Has " + gameObject.GetEntityId());

            Vector3 toPlayer = _target.position + targetOffset - transform.position;

            if (toPlayer.sqrMagnitude > _sqrMaxDetectionDistance)
                continue;

            // Игрок почти не сдвинулся — не пересчитываем поворот
            if ((_target.position - _lastTargetPosition).sqrMagnitude
                < movementThreshold * movementThreshold)
                continue;

            _lastTargetPosition = _target.position;

            if (toPlayer.sqrMagnitude > 0.0001f)
                _targetRotation = Quaternion.LookRotation(toPlayer);
        }
    }

    private IEnumerator LightRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            pointlight.enabled = !pointlight.enabled;
        }
    }


    private void LateUpdate()
    {
        if (rotationSpeed > 0f)
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, _targetRotation, rotationSpeed * Time.deltaTime);
        else
            transform.rotation = _targetRotation;
    }
}