using UnityEngine;

public class CameraFade : MonoBehaviour
{
    [Header("Что отслеживаем")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float fadeStartDistance = 5f;
    [SerializeField] private float fadeEndDistance = 1.5f;

    [Header("Прозрачность")]
    [Range(0f, 1f)]
    [SerializeField] private float minAlpha = 0.15f;
    [SerializeField] private float fadeSpeed = 5f;

    private Material[] _materials;      // все клоны материалов
    private int[] _colorPropertyIds;    // _BaseColor или _Color — у каждого свой
    private Color[] _baseColors;        // исходный цвет (RGB), чтобы не терять
    private float _targetAlpha = 1f;

    private MaterialPropertyBlock _mpb;
    private Renderer[] _renderers;
    private int[] _colorIds;

    void Start()
    {
        // ⬇ Все рендереры на объекте и всех детях
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        if (renderers.Length == 0)
        {
            Debug.LogError($"{name}: не найдено ни одного Renderer!", this);
            enabled = false;
            return;
        }

        // Собираем материалы: у SkinnedMesh может быть несколько на один рендерер
        var matList = new System.Collections.Generic.List<Material>();
        foreach (var r in renderers)
        {
            foreach (var m in r.materials) // .materials (не .material) = массив копий
            {
                if (m == null) continue;
                matList.Add(m);
            }
        }

        _materials = matList.ToArray();
        _colorPropertyIds = new int[_materials.Length];
        _baseColors = new Color[_materials.Length];

        for (int i = 0; i < _materials.Length; i++)
        {
            Material mat = _materials[i];
            SetupTransparency(mat);

            // Определяем, как называется свойство цвета у этого шейдера
            string propName = mat.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
            int id = Shader.PropertyToID(propName);
            _colorPropertyIds[i] = id;
            _baseColors[i] = mat.GetColor(id);

            if (!mat.HasProperty(propName))
                Debug.LogWarning($"{mat.name}: нет ни _BaseColor, ни _Color — прозрачность не сработает", mat);
        }

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        _mpb = new MaterialPropertyBlock();
        _renderers = GetComponentsInChildren<Renderer>(true);
        _colorIds = new int[_renderers.Length];

        for (int i = 0; i < _renderers.Length; i++)
        {
            var mat = _renderers[i].sharedMaterial;
            _colorIds[i] = Shader.PropertyToID(
                mat.HasProperty("_BaseColor") ? "_BaseColor" : "_Color");
        }

        if (cameraTransform == null) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (cameraTransform == null) return;

        float dist = Vector3.Distance(cameraTransform.position, transform.position);

        if (dist >= fadeStartDistance)
            _targetAlpha = 1f;
        else if (dist <= fadeEndDistance)
            _targetAlpha = minAlpha;
        else
        {
            float t = Mathf.InverseLerp(fadeStartDistance, fadeEndDistance, dist);
            _targetAlpha = Mathf.Lerp(1f, minAlpha, t);
        }

        for (int i = 0; i < _materials.Length; i++)
        {
            Material mat = _materials[i];
            if (mat == null) continue;

            Color c = _baseColors[i];              // RGB не трогаем
            c.a = Mathf.MoveTowards(
                mat.GetColor(_colorPropertyIds[i]).a,
                _targetAlpha,
                fadeSpeed * Time.deltaTime);

            mat.SetColor(_colorPropertyIds[i], c);
        }

        for (int i = 0; i < _renderers.Length; i++)
        {
            _renderers[i].GetPropertyBlock(_mpb);
            Color c = _mpb.GetColor(_colorIds[i]);
            if (c == default) c = Color.white;   // если блока ещё нет
            c.a = Mathf.MoveTowards(c.a, _targetAlpha, fadeSpeed * Time.deltaTime);
            _mpb.SetColor(_colorIds[i], c);
            _renderers[i].SetPropertyBlock(_mpb);
        }
    }

    // ⬇ Включаем режим Transparent для копии материала
    private void SetupTransparency(Material mat)
    {
        // URP / HDRP
        if (mat.HasProperty("_Surface"))
        {
            mat.SetFloat("_Surface", 1);        // 1 = Transparent
            mat.SetFloat("_Blend", 0);          // 0 = Alpha
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
        // Built-in Standard
        else if (mat.HasProperty("_Mode"))
        {
            mat.SetFloat("_Mode", 2);           // 2 = Fade
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }
    }

    void OnDestroy()
    {
        if (_materials == null) return;
        foreach (var m in _materials) if (m != null) Destroy(m);
    }
}