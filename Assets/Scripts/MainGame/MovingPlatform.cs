using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Vector3 extendOffset = new Vector3(3f, 0f, 0f);
    [SerializeField] private float moveTime = 1.2f;
    [SerializeField] private bool autoRemove = false; // Возвращается обратно
    [SerializeField] private float autoRemoveDelay = 3f;
    [SerializeField] private bool allowRemove = true; // Выдвигается но не задвигается
    public UnityEvent onMoved;
    public UnityEvent onRemoved;

    Vector3 _closedPos;
    Vector3 _MovedPos;
    bool _isMove = false;
    bool _isMoving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _closedPos = transform.position;
        _MovedPos = _closedPos + extendOffset;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Move()
    {
        if (_isMove || _isMoving) return;
        StartCoroutine(MoveRoutine(_MovedPos, true));
    }

    public void Remove()
    {
        if (!allowRemove) return;
        if (!_isMove || _isMoving) return;
        StartCoroutine(MoveRoutine(_closedPos, false));
    }

    public void Toggle()
    {
        if (_isMove) Remove();
        else Move();
    }

    private IEnumerator MoveRoutine(Vector3 target, bool newState)
    {
        _isMoving = true;
        if (SoundManager.Instance != null)
            SoundManager.Instance.platformStartMove(gameObject);

        Vector3 from = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, moveTime);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(from, target, eased);
            yield return null;
        }
        transform.position = target;

        if (SoundManager.Instance != null)
            SoundManager.Instance.platformStopMove(gameObject);

        _isMove = newState;
        _isMoving = false;

        if (_isMove) onMoved?.Invoke();
        else onRemoved?.Invoke();

        // Автовозврат
        if (autoRemove && _isMove && allowRemove)
        {
            yield return new WaitForSeconds(autoRemoveDelay);
            if (_isMove && !_isMoving) Remove();
        }
    }
}
