using UnityEngine;

public class LevelTrigger : MonoBehaviour
{
    [SerializeField] GameObject LevelUnload;
    [SerializeField] GameObject LevelLoad;
    [SerializeField] private GameObject[] objectsToHideAtStart;
    string playerTag = "Player";

    bool _Triggered;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LevelLoad.gameObject.SetActive(false);

        if (objectsToHideAtStart == null)
            return;

        foreach (GameObject objectToHide in objectsToHideAtStart)
        {
            if (objectToHide != null)
                objectToHide.SetActive(false);
        }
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
