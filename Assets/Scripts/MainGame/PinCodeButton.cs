using UnityEngine;

public class PinCodeButton : MonoBehaviour
{
    [Tooltip("Уникальный номер этой кнопки (например, 1, 2, 3...)")]
    [SerializeField] private int buttonId;
    [SerializeField] PinCodeManager manager;

    private InteractionButton _interactButton;

    private void Start()
    {
        _interactButton = GetComponent<InteractionButton>();

        // Подписываемся на событие нажатия от InteractionButton
        _interactButton.onPressed.AddListener(OnButtonPressed);
    }

    private void OnButtonPressed()
    {
        if (manager != null)
        {
            manager.PressButton(buttonId);
        }
    }
}
