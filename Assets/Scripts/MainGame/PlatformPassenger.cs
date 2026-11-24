using UnityEngine;

public class PlatformPassenger : MonoBehaviour
{
    private Vector3 _lastPos;

    void Start() => _lastPos = transform.position;

    void LateUpdate()
    {
        Vector3 delta = transform.position - _lastPos;
        if (delta.sqrMagnitude < 0.0001f) return;

        Vector3 center = transform.position + Vector3.up * 0.5f;
        Vector3 halfExtents = new Vector3(
            transform.localScale.x * 0.5f,
            0.5f,
            transform.localScale.z * 0.5f);

        Collider[] onPlatform = Physics.OverlapBox(
            center, halfExtents, transform.rotation);

        foreach (var c in onPlatform)
        {
            if (!c.CompareTag("Player")) continue;

            if (c.TryGetComponent<CharacterController>(out var cc))
            {
                cc.enabled = false;
                c.transform.position += delta;
                cc.enabled = true;
            }
            else
            {
                c.transform.position += delta;
            }
        }

        _lastPos = transform.position;
    }
}