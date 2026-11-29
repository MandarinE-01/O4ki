using UnityEngine;
using UnityEngine.Events;

public class FirstTouchTrigger : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    [Header("Событие (сработает 1 раз)")]
    public UnityEvent onFirstTouch;

    private bool _hasTriggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered) return;

        if (other.CompareTag(playerTag))
        {
            _hasTriggered = true;
            onFirstTouch?.Invoke();
            Debug.Log($"{name}: Первое касание");
        }
    }
}
