using System.Collections;
using TMPro;
using UnityEngine;

public class CutsceneText : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    public float typingSpeed = 0.05f; // Скорость печати (меньше = быстрее)

    void Start()
    {
        textUI.text = ""; // Очищаем текст при старте
    }

    // Вызывай этот метод, чтобы показать текст
    public void ShowText(string newText)
    {
        StopAllCoroutines(); // Останавливаем предыдущую печать, если она была
        StartCoroutine(TypeText(newText));
    }

    private IEnumerator TypeText(string textToType)
    {
        textUI.text = "";
        foreach (char letter in textToType.ToCharArray())
        {
            textUI.text += letter; // Добавляем по одной букве
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}