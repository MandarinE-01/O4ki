using UnityEngine;
using UnityEngine.UI;

public class SymbiosisInteract : MonoBehaviour
{
    public Transform player;
    [SerializeField] private Transform objectFlora;
    public int distance = 3; // Дистанция до которой игрок может впринципе подойти к био флоре
    public KeyCode InteractButton = KeyCode.E;
    MovementScript playerScript;
    public Transform UIInterface;

    [SerializeField] private float speedMnozitel = 2f; // Во сколько раз увеличить скорость
    [SerializeField] private float speedDuration = 5f;

    private float currentTimer = 0f;

    [SerializeField] private Slider ScaleBar;
    [SerializeField] private float duration = 3;
    private bool completed = false;


    // Start is called before the first frame update
    void Start()
    {
        currentTimer = 0;
        UIInterface.gameObject.SetActive(false);
        if (ScaleBar != null) {
            ScaleBar.value = 0;
            ScaleBar.gameObject.SetActive(false);
        }
        if (playerScript == null && player != null)
        {
            playerScript = player.GetComponent<MovementScript>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (objectFlora == null) 
        { 
            UIInterface.gameObject.SetActive(false); return;
        }

        float dist = Vector3.Distance(player.position, objectFlora.position);
        bool inRange = dist <= distance;

        if (UIInterface != null)
            UIInterface.gameObject.SetActive(inRange && !completed);

        if (objectFlora == null)
        {
            if (UIInterface != null) UIInterface.gameObject.SetActive(false);
            if (ScaleBar != null) ScaleBar.value = 0f;
            return;
        }

        if (!completed && inRange && Input.GetKey(InteractButton))
        {
            currentTimer += Time.deltaTime;
            ScaleBar.gameObject.SetActive(true);

            if (currentTimer >= duration)
            {
                currentTimer = duration;
                completed = true;
                OnHoldComplete();
            }
        }
        else
        {
            currentTimer = 0;
            if (ScaleBar != null)
            {
                ScaleBar.value = 0;
                ScaleBar.gameObject.SetActive(false);
            }
        }

        float progress = currentTimer / duration;

        if (ScaleBar != null)
        {
            ScaleBar.value = progress;
        }
    }

    void OnHoldComplete()
    {
        completed = false;
        UIInterface.gameObject.SetActive(false);

        if (playerScript != null)
        {
            playerScript.ApplySpeedMnozitel(speedMnozitel, speedDuration);
        }

        float currentSpeed = playerScript.speed;
        Debug.Log($"Флора была подобрана: {currentSpeed}");
        Destroy(objectFlora.gameObject);
        if (ScaleBar != null) ScaleBar.value = 0f;
    }
}
