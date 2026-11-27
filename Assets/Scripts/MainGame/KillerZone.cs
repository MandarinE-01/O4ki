using UnityEngine;

public class KillerZone : MonoBehaviour
{
    string targetTag = "Player";
    string deathReason = "Смерть от падения/кислоты";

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
        if (!other.CompareTag(targetTag)) {
            return;
        }

        if (other.TryGetComponent<MovementScript>(out var movement))
        {
            movement.Die(deathReason);
        }
    }
}
