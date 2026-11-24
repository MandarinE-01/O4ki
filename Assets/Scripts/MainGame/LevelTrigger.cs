using UnityEngine;

public class LevelTrigger : MonoBehaviour
{
    [SerializeField] GameObject LevelUnload;
    [SerializeField] GameObject LevelLoad;
    string playerTag = "Player";

    bool _Triggered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelLoad.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        if (_Triggered) return;

        _Triggered = true;

        if (LevelUnload != null && other.CompareTag(playerTag))
        {
            LevelUnload.gameObject.SetActive(false);
            LevelLoad.gameObject.SetActive(true);
        }
    }
}
