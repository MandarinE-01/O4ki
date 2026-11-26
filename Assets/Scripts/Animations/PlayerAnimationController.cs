using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAnimationController : MonoBehaviour
{
    public event Action OnFootstep;


    [field: SerializeField] public MovementScript Movement { get; private set; }
    [SerializeField] private Animator animator;
    [SerializeField] private float minWeight = 0.5f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrouned");

    public bool IsDead { get; private set; }
    public bool LockRotation { get; set; }

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (Movement == null)
            Movement = GetComponent<MovementScript>();

        if (animator != null)
            animator.applyRootMotion = false;

        Movement.OnJump += TriggerJump;
    }

    private void Update()
    {
        if (animator == null || Movement == null)
            return;

        float speed = Movement.GetVelocityMagnitube();
        if (Movement.IsLandingLocked) speed = 0f;

        animator.SetFloat(SpeedHash, speed);
        animator.SetBool(IsGroundedHash, Movement.IsGrounded());
    }

    public void TriggerJump()
    {
        if (IsDead || animator == null)
            return;

        animator.ResetTrigger(JumpHash);
        animator.SetTrigger(JumpHash);
    }

    public void TriggerDeath()
    {
        if (IsDead || animator == null)
            return;

        IsDead = true;
        LockRotation = true;
        animator.ResetTrigger(JumpHash);
        animator.SetTrigger(DeathHash);
    }

    public void ResetDeath()
    {
        IsDead = false;
        LockRotation = false;
        animator.ResetTrigger(DeathHash);
    }

    public void Footstep(AnimationEvent animationEvent)
    {
        if (animationEvent.animatorClipInfo.weight < minWeight) return;
        OnFootstep?.Invoke();
    }
}