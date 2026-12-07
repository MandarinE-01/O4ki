using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class Tutorial : MonoBehaviour
{
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private PlayableDirector cutscene;

    private CanvasGroup tutorialGroup;
    [SerializeField] private GameObject[] tutorialTexts = new GameObject[0];
    private CanvasGroup[] _tutorialTextGroups;
    [SerializeField, Min(0f)] private float textRevealInterval = 1f;
    [SerializeField, Min(0f)] private float delayAfterCutsceneStarts = 2f;
    [SerializeField, Min(0f)] private float fadeDuration = 0.5f;
    [SerializeField, Min(0f)] private float visibleDuration = 4f;

    private bool _hasStarted;
    private Coroutine _delayCoroutine;
    private Coroutine _tutorialCoroutine;

    private void Awake()
    {
        if (tutorialPanel == null)
        {
            Debug.LogError("Не назначена панель туториала.", this);
            enabled = false;
            return;
        }

        tutorialGroup = tutorialPanel.GetComponent<CanvasGroup>();
        if (tutorialGroup == null)
            tutorialGroup = tutorialPanel.AddComponent<CanvasGroup>();

        tutorialPanel.SetActive(true);
        SetAlpha(0f);
        tutorialGroup.interactable = false;
        tutorialGroup.blocksRaycasts = false;

        if (tutorialTexts == null)
            tutorialTexts = new GameObject[0];

        _tutorialTextGroups = new CanvasGroup[tutorialTexts.Length];
        for (int i = 0; i < tutorialTexts.Length; i++)
        {
            if (tutorialTexts[i] == null)
                continue;

            CanvasGroup textGroup = tutorialTexts[i].GetComponent<CanvasGroup>();
            if (textGroup == null)
                textGroup = tutorialTexts[i].AddComponent<CanvasGroup>();

            _tutorialTextGroups[i] = textGroup;
            textGroup.alpha = 0f;
            tutorialTexts[i].SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (cutscene != null)
        {
            cutscene.played += OnCutscenePlayed;
            cutscene.stopped += OnCutsceneStopped;
        }
    }

    private void OnDisable()
    {
        if (cutscene != null)
        {
            cutscene.played -= OnCutscenePlayed;
            cutscene.stopped -= OnCutsceneStopped;
        }

        StopTutorialCoroutines();
        HideTutorial();
    }

    private void Start()
    {
        if (cutscene == null)
        {
            Debug.LogError("Не назначена катсцена для туториала.", this);
            return;
        }

        CheckCutsceneStarted();
    }

    private void Update()
    {
        if (!_hasStarted && _delayCoroutine == null && cutscene != null)
            CheckCutsceneStarted();
    }

    private void CheckCutsceneStarted()
    {
        if (cutscene.state == PlayState.Playing)
            ScheduleTutorial();
    }

    private void OnCutscenePlayed(PlayableDirector director)
    {
        ScheduleTutorial();
    }

    private void OnCutsceneStopped(PlayableDirector director)
    {
        StopTutorialCoroutines();
        HideTutorial();
        _hasStarted = false;
    }

    private void StopTutorialCoroutines()
    {
        if (_delayCoroutine != null)
        {
            StopCoroutine(_delayCoroutine);
            _delayCoroutine = null;
        }

        if (_tutorialCoroutine != null)
        {
            StopCoroutine(_tutorialCoroutine);
            _tutorialCoroutine = null;
        }
    }

    private void HideTutorial()
    {
        if (tutorialGroup != null)
        {
            SetAlpha(0f);
            tutorialGroup.interactable = false;
            tutorialGroup.blocksRaycasts = false;
        }

        SetTutorialTextsActive(false);
    }

    private void ScheduleTutorial()
    {
        if (_hasStarted || _delayCoroutine != null)
            return;

        _delayCoroutine = StartCoroutine(WaitAndShowTutorial());
    }

    private IEnumerator WaitAndShowTutorial()
    {
        if (delayAfterCutsceneStarts > 0f)
            yield return new WaitForSecondsRealtime(delayAfterCutsceneStarts);

        _delayCoroutine = null;
        if (cutscene != null && cutscene.state == PlayState.Playing)
            ShowTutorial();
    }

    public void ShowTutorial()
    {
        if (_hasStarted || !isActiveAndEnabled || cutscene == null || cutscene.state != PlayState.Playing)
            return;

        _hasStarted = true;
        _tutorialCoroutine = StartCoroutine(ShowAndHideTutorial());
    }

    private IEnumerator ShowAndHideTutorial()
    {
        yield return Fade(0f, 1f);
        tutorialGroup.interactable = true;
        tutorialGroup.blocksRaycasts = true;

        for (int i = 0; i < tutorialTexts.Length; i++)
        {
            if (i > 0 && textRevealInterval > 0f)
                yield return new WaitForSecondsRealtime(textRevealInterval);

            if (tutorialTexts[i] == null)
                continue;

            tutorialTexts[i].SetActive(true);
            yield return FadeText(_tutorialTextGroups[i], 0f, 1f);
        }

        yield return new WaitForSecondsRealtime(visibleDuration);
        yield return FadeOutTutorialTexts();

        tutorialGroup.interactable = false;
        tutorialGroup.blocksRaycasts = false;
        yield return Fade(1f, 0f);
        _tutorialCoroutine = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeDuration <= 0f)
        {
            SetAlpha(to);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(from, to, elapsed / fadeDuration));
            yield return null;
        }

        SetAlpha(to);
    }

    private void SetAlpha(float alpha)
    {
        tutorialGroup.alpha = alpha;
    }

    private IEnumerator FadeText(CanvasGroup textGroup, float from, float to)
    {
        if (textGroup == null)
            yield break;

        if (fadeDuration <= 0f)
        {
            textGroup.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            textGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        textGroup.alpha = to;
    }

    private IEnumerator FadeOutTutorialTexts()
    {
        if (fadeDuration <= 0f)
        {
            SetTutorialTextsActive(false);
            yield break;
        }

        float[] startAlphas = new float[_tutorialTextGroups.Length];
        for (int i = 0; i < _tutorialTextGroups.Length; i++)
        {
            if (_tutorialTextGroups[i] != null)
                startAlphas[i] = _tutorialTextGroups[i].alpha;
        }

        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            for (int i = 0; i < _tutorialTextGroups.Length; i++)
            {
                if (_tutorialTextGroups[i] != null)
                    _tutorialTextGroups[i].alpha = Mathf.Lerp(startAlphas[i], 0f, t);
            }
            yield return null;
        }

        SetTutorialTextsActive(false);
    }

    private void SetTutorialTextsActive(bool isActive)
    {
        if (tutorialTexts == null)
            return;

        foreach (GameObject tutorialText in tutorialTexts)
        {
            if (tutorialText != null)
                tutorialText.SetActive(isActive);
        }
    }
}
