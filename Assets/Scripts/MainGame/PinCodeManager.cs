using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PinCodeManager : MonoBehaviour
{
    [Tooltip("ID кнопок в том порядке, в котором их надо нажимать")]
    [SerializeField] private List<int> correctSequence = new List<int> { 1, 2, 3 };

    [Header("События")]
    public UnityEvent onSuccess; // Когда код введен верно
    public UnityEvent onFail; // Когда нажали не ту кнопку
    public UnityEvent<int> onButtonPressed; // Передает ID нажатой кнопки (для звуков)

    private int _currentIndex = 0;
    private bool _isSolved = false;

    public void PressButton(int buttonId)
    {
        if (_isSolved) return; // Если уже разгадали, кнопки не работают

        // Если нажата правильная кнопка
        if (correctSequence[_currentIndex] == buttonId)
        {
            _currentIndex++;
            onButtonPressed?.Invoke(buttonId);

            // Если ввели всю последовательность
            if (_currentIndex >= correctSequence.Count)
            {
                _isSolved = true;
                onSuccess?.Invoke();
                Debug.Log("Пин-код верный! Событие активировано.");
            }
        }
        else
        {
            // Если ошибка "- прогресс"
            _currentIndex = 0;
            onFail?.Invoke();
            Debug.Log("Ошибка! Последовательность сброшена.");

            // Если игрок нажал на первую кнопку кода, но ошибся на второй,
            // то нужно проверить, не начал ли он заново с первой?
            if (correctSequence[0] == buttonId)
            {
                _currentIndex = 1;
                onButtonPressed?.Invoke(buttonId);
            }
        }
    }

    // Если захочешь сбрасывать код вручную (например, при перезапуске уровня)
    public void ResetPuzzle()
    {
        _currentIndex = 0;
        _isSolved = false;
    }
}
