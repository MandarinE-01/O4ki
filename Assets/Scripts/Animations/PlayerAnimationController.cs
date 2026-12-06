using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerAnimationController : MonoBehaviour
{
    public event Action OnFootstep;


    [SerializeField] private Animator animator;
    [SerializeField] private float minWeight = 0.5f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int LandingHash = Animator.StringToHash("Landing");
    private static readonly int DeathHash = Animator.StringToHash("Death");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrouned");

    public bool IsDead { get; private set; }
    public bool LockRotation { get; set; }

    private MovementScript movementScript;

    private void Start()
    {
        movementScript = MovementScript.Instance;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        movementScript.OnJump += TriggerJump;
        movementScript.OnLanding += TriggerLanding;
    }

    private void Update()
    {
        if (animator == null || movementScript == null)
            return;

        animator.SetFloat(SpeedHash, movementScript.GetVelocityMagnitube());
        animator.SetBool(IsGroundedHash, movementScript.IsGrounded());
    }

    public void TriggerJump()
    {
        if (IsDead || animator == null)
            return;

        animator.ResetTrigger(JumpHash);
        animator.SetTrigger(JumpHash);
    }

    public void TriggerLanding(float fallDistance)
    {
        if (IsDead || animator == null)
            return;

        animator.ResetTrigger(LandingHash);
        animator.SetTrigger(LandingHash);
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