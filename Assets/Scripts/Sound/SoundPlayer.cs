using UnityEngine;

public class SoundPlayer : MonoBehaviour
{
    [SerializeField] private PlayerAnimationController _playerAnimationController;

    private void Start()
    {
        _playerAnimationController ??= GetComponent<PlayerAnimationController>();
        if (SoundManager.Instance == null) Debug.LogError("Запусти игру через меню!");

        _playerAnimationController.OnFootstep += PlaySoundFootstep;
        _playerAnimationController.Movement.OnJump += PlaySoundJumpUp;
    }
    public void PlaySoundFootstep()
    {
        SoundManager.Instance.PlayFootstep(gameObject);
    }
    public void PlaySoundJumpUp()
    {
        SoundManager.Instance.PlayJumpUp(gameObject);
    }
    public void PlaySoundJumpDown()
    {
        SoundManager.Instance.PlayJumpDown(gameObject);
    }
}
