using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneText : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    [SerializeField] private TextMeshProUGUI skipText;
    public float typingSpeed = 0.05f;

    [SerializeField] private float _timeToView;
    [SerializeField] private float _timeToHide;

    private PlayableDirector _director;

    void Start()
    {
        if (textUI != null)
            textUI.text = "";

        _director = GetComponent<PlayableDirector>();

        if (skipText != null)
            skipText.gameObject.SetActive(false);
        else
            Debug.LogWarning("Не назначен TMP-текст 'Пропустить' для катсцены.", this);
    }

    private void Update()
    {
        if (_director == null)
            return;

        bool isPlaying = _director.state == PlayState.Playing;
        if (skipText != null && skipText.gameObject.activeSelf != isPlaying)
            skipText.gameObject.SetActive(isPlaying);

        if (isPlaying && Input.GetKeyDown(KeyCode.Return))
            SkipTimeline();
    }

    private void SkipTimeline()
    {
        StopAllCoroutines();
        if (textUI != null)
            textUI.text = "";

        if (skipText != null)
            skipText.gameObject.SetActive(false);

        _director.time = _director.duration;
        _director.Evaluate();
        _director.Stop();
    }

    public void ShowText(string newText)
    {
        StopAllCoroutines();
        StartCoroutine(TypeText(newText));
    }

    private IEnumerator TypeText(string textToType)
    {
        textUI.text = "";
        textUI.color = new Color(textUI.color.r, textUI.color.g, textUI.color.b, 255);
        foreach (char letter in textToType.ToCharArray())
        {
            textUI.text += letter; // Добавляем по одной букве
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(_timeToView);


        float timer = 0f;

        while (timer < _timeToHide )
        {
            timer += Time.unscaledDeltaTime;

            if (_timeToHide == 0) break;
            float alpha = Mathf.Lerp(1f, 0f, timer / _timeToHide);

            textUI.color = new Color(textUI.color.r, textUI.color.g, textUI.color.b, alpha);
            yield return null;
        }
    }


    [ContextMenu("Test")]
    public void ShowTextTest()
    {
        StopAllCoroutines(); // Останавливаем предыдущую печать, если она была
        StartCoroutine(TypeText("Доброе утро!"));
    }
}