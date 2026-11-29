using System.Collections;
using UnityEngine;

public class LiftDoorScript : MonoBehaviour
{
    [SerializeField] Transform doorTransform;

    [SerializeField] Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] float moveTime = 1f;
    [SerializeField] private bool autoClose;
    [SerializeField] private float timeToAutoClose = 1f;

    Vector3 _closedPos;
    Vector3 _openPos;
    bool _isOpen = false;
    bool _isMoving = false;

    void Start()
    {
        if (doorTransform == null) doorTransform = transform;
        _closedPos = doorTransform.position;
        _openPos = _closedPos + openOffset;
    }

    public void Open()
    {
        if (_isOpen || _isMoving) return;
        StartCoroutine(MoveRoutine(_openPos, true));
    }

    public void Close()
    {
        if (!_isOpen || _isMoving) return;
        StartCoroutine(MoveRoutine(_closedPos, false));
    }

    public void Toggle()
    {
        if (_isOpen) Close();
        else Open();
    }

    private IEnumerator MoveRoutine(Vector3 target, bool newState)
    {
        _isMoving = true;
        SoundManager.Instance.PlayDoor(gameObject);

        Vector3 from = doorTransform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, moveTime);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            doorTransform.position = Vector3.Lerp(from, target, eased);
            yield return null;
        }
        doorTransform.position = target;

        _isOpen = newState;
        _isMoving = false;

        if (autoClose)
        {
            yield return new WaitForSeconds(timeToAutoClose);
            Close();
        }
    }
}