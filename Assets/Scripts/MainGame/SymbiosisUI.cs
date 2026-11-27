using UnityEngine;
using UnityEngine.UI;

public class SymbiosisUI : MonoBehaviour
{
    [SerializeField] Image speedBar;
    [SerializeField] Image gravityBar;
    [SerializeField] Image scaleBar;

    [SerializeField] private bool hideWhenNotWork = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var movement = MovementScript.Instance;
        if (movement == null) return;

        UpdateBar(speedBar, movement.SpeedEffectProgress);
        UpdateBar(gravityBar, movement.GravityEffectProgress);
        UpdateBar(scaleBar, movement.ScaleEffectProgress);
    }

    private void UpdateBar(Image bar, float progress)
    {
        if (bar == null) return;

        bool active = progress > 0.001f;

        if (hideWhenNotWork && bar.gameObject.activeSelf != active)
            bar.gameObject.SetActive(active);

        if (active)
            bar.fillAmount = progress;
    }
}
