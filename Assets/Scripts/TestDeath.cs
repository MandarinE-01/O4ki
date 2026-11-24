using UnityEngine;

public class TestDeath : MonoBehaviour
{
    // Сюда мы перетащим наш экран смерти
    public DeathScreen deathScreen;

    void Update()
    {
        // Если нажать на клавишу "K" на клавиатуре
        if (Input.GetKeyDown(KeyCode.K))
        {
            if (deathScreen != null)
            {
                Debug.Log("Тест: Игрок умер!");
                deathScreen.ShowDeathScreen(); // Включаем экран смерти
            }
            else
            {
                Debug.LogError("Ошибка: Экран смерти не привязан в Инспекторе!");
            }
        }
    }
}