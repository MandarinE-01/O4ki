using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class InteractionButton : MonoBehaviour, IInteractable
{
    [SerializeField] private float holdDuration = 0f;
    [SerializeField] private Transform interactPoint;

    [SerializeField] private bool oneShot = false; //Один раз или  много?

    [SerializeField] private Transform buttonVisual;
    [SerializeField] private float pressDepth = 0.03f;
    [SerializeField] private float pressAnimTime = 0.1f;
    [SerializeField] private float returnDelay = 0.3f;


    public UnityEvent onPressed;

    private bool _used = false;
    private bool _animating = false;
    private Vector3 _restPos;
    private Vector3 _pressedPos;

    void Start()
    {
        if (buttonVisual != null)
        {
            _restPos = buttonVisual.localPosition;
            _pressedPos = _restPos + Vector3.down * pressDepth;
        }
    }
    public Transform GetTransform()
    {
        if (interactPoint != null)
        {
            return interactPoint;
        }
        else
        {
            return transform;
        }
    }

    public float InteractionDuration => holdDuration;

    public bool CanInteract()
    {
        if (oneShot && _used) return false;
        if (_animating) return false;
        return true;
    }

    public void OnInteractComplete(GameObject interactor)
    {
        _used = true;
        onPressed?.Invoke();

        if (buttonVisual != null)
            StartCoroutine(PressRoutine());
    }

    private IEnumerator PressRoutine()
    {
        _animating = true;
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayButton(gameObject);

        yield return MoveVisual(_pressedPos, pressAnimTime);

        if (oneShot)
        {
            _animating = false;
            yield break;
        }

        yield return new WaitForSeconds(returnDelay);
        yield return MoveVisual(_restPos, pressAnimTime);

        _animating = false;
    }

    private IEnumerator MoveVisual(Vector3 target, float duration)
    {
        Vector3 from = buttonVisual.localPosition;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.01f, duration);
            float eased = Mathf.SmoothStep(0f, 1f, t);
            buttonVisual.localPosition = Vector3.Lerp(from, target, eased);
            yield return null;
        }
        buttonVisual.localPosition = target;
    }
}