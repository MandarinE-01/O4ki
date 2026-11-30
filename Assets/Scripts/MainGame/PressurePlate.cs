using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PressurePlate : MonoBehaviour
{
    [SerializeField] private string activatorTag = "Player";
    [SerializeField] private LayerMask activatorLayers = ~0;

    [SerializeField] private float holdTime = 0.5f;
    [SerializeField] private bool oneShot = false;

    [SerializeField] private Transform plateVisual;
    [SerializeField] private float pressDepth = 0.05f;
    [SerializeField] private float visualSpeed = 10f;

    public UnityEvent onPressed;
    public UnityEvent onReleased;
    public UnityEvent onHoldStart;

    readonly HashSet<Collider> _objectsOnPlate = new HashSet<Collider>();
    bool _isPressed = false;
    bool _usedOnce = false;
    Coroutine _holdRoutine;

    Vector3 _visualRestPos;
    Vector3 _visualPressedPos;

    void Start()
    {
        var col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError($"{name}: мер Collider!", this);
            enabled = false;
            return;
        }
        if (!col.isTrigger)
        {
            Debug.LogWarning($"{name}: Collider.isTrigger = false.", this);
        }

        if (plateVisual != null)
        {
            _visualRestPos = plateVisual.localPosition;
            _visualPressedPos = _visualRestPos + Vector3.down * pressDepth;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsActivator(other)) return;
        AddObject(other);
    }

    void OnTriggerExit(Collider other)
    {
        if (!_objectsOnPlate.Contains(other)) return;

        _objectsOnPlate.Remove(other);

        if (_objectsOnPlate.Count == 0)
            HandleAllLeft();
    }

    private bool IsActivator(Collider other)
    {
        if (other.isTrigger) return false;
        if (!string.IsNullOrEmpty(activatorTag) && !other.CompareTag(activatorTag)) return false;

        if (activatorLayers.value != ~0 &&
            ((1 << other.gameObject.layer) & activatorLayers.value) == 0)
            return false;

        return true;
    }

    private void AddObject(Collider col)
    {
        if (oneShot && _usedOnce) return;
        if (_objectsOnPlate.Contains(col)) return;

        _objectsOnPlate.Add(col);

        if (_objectsOnPlate.Count == 1 && !_isPressed)
        {
            onHoldStart?.Invoke();
            StartHold();
        }
    }

    private void StartHold()
    {
        if (_holdRoutine != null) StopCoroutine(_holdRoutine);
        _holdRoutine = StartCoroutine(HoldRoutine());
    }

    private IEnumerator HoldRoutine()
    {
        if (holdTime > 0f)
            yield return new WaitForSeconds(holdTime);

        if (_objectsOnPlate.Count == 0) yield break;

        _isPressed = true;
        _holdRoutine = null;
        onPressed?.Invoke();
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPlateDown(gameObject);

        if (oneShot) _usedOnce = true;
    }

    private void HandleAllLeft()
    {
        if (_holdRoutine != null)
        {
            StopCoroutine(_holdRoutine);
            _holdRoutine = null;
        }

        if (!_isPressed) return;
        if (oneShot && _usedOnce) return;

        _isPressed = false;
        onReleased?.Invoke();
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayPlateUp(gameObject);
    }

    void Update()
    {
        if (plateVisual == null) return;

        Vector3 target = _isPressed ? _visualPressedPos : _visualRestPos;
        plateVisual.localPosition = Vector3.Lerp(
            plateVisual.localPosition, target, visualSpeed * Time.deltaTime);
    }
}