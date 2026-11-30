using System.Collections;
using UnityEngine;

public class LiftDoorScript : MonoBehaviour
{
    [SerializeField] Transform doorTransform;

    [SerializeField] Vector3 openOffset = new Vector3(0f, 3f, 0f);
    [SerializeField] float moveTime = 1f;
    [SerializeField] private bool autoClose;
    [SerializeField] private float timeToAutoClose = 1f;
    [SerializeField] string doorID;

    Vector3 _closedPos;
    Vector3 _openPos;
    bool _isOpen = false;
    bool _isMoving = false;

    void Start()
    {
        if (doorTransform == null) doorTransform = transform;
        _closedPos = doorTransform.position;
        _openPos = _closedPos + openOffset;

        if (!string.IsNullOrEmpty(doorID))
        {
            if (PlayerPrefs.GetInt("Door_" + doorID, 0) == 1)
            {
                doorTransform.position = _openPos;
                _isOpen = true;
            }
        }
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
        if (SoundManager.Instance != null)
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

        if (!string.IsNullOrEmpty(doorID))
        {
            PlayerPrefs.SetInt("Door_" + doorID, _isOpen ? 1 : 0);
            PlayerPrefs.Save();
        }

        if (autoClose)
        {
            yield return new WaitForSeconds(timeToAutoClose);
            Close();
        }
    }
}