using System.Collections;
using TMPro;
using UnityEngine;

public class TextGlitch : MonoBehaviour
{
    public TextMeshProUGUI buttonText;
    private string originalText;

    // Добавили маленькие буквы, большие, цифры и спецсимволы
    private string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_+-=[]{}|;:,.<>?";
    private bool isGlitching = false;

    void Awake()
    {
        if (buttonText != null) originalText = buttonText.text;
    }

    public IEnumerator Scramble(float duration)
    {
        if (isGlitching) yield break;
        isGlitching = true;

        char[] currentText = originalText.ToCharArray();
        float timer = 0f;

        while (timer < duration)
        {
            // Используем Realtime, чтобы эффект не зависел от пауз в игре
            timer += Time.unscaledDeltaTime;

            // Выбираем ОДНУ случайную букву в слове
            int randomIndex = Random.Range(0, currentText.Length);

            if (currentText[randomIndex] != ' ')
            {
                // Меняем её на случайный символ
                currentText[randomIndex] = chars[Random.Range(0, chars.Length)];
                buttonText.text = new string(currentText);
            }

            // Скорость появления новых символов (0.12 = медленно и атмосферно)
            yield return new WaitForSecondsRealtime(0.12f);
        }

        buttonText.text = originalText;
        isGlitching = false;
    }
}