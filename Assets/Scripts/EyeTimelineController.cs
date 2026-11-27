using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class EyeTimelineController : MonoBehaviour
{
    private Image uiImage;
    private Material runtimeMaterial;

    [Range(-1f, 1f)]
    public float openAmount = 0f;

    public string shaderReferenceName = "_Float";

    void OnEnable()
    {
        uiImage = GetComponent<Image>();
        if (uiImage != null && uiImage.material != null)
        {
            runtimeMaterial = new Material(uiImage.material);
            uiImage.material = runtimeMaterial;
        }
    }

    void Update()
    {
        if (runtimeMaterial != null)
        {
            runtimeMaterial.SetFloat(shaderReferenceName, openAmount);
        }
    }
}
