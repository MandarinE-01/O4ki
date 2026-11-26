using System.Collections;
using TMPro;
using UnityEngine;

public class CutsceneText : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    public float typingSpeed = 0.05f;

    [SerializeField] private float _timeToView;
    [SerializeField] private float _timeToHide;


    void Start()
    {
        textUI.text = "";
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