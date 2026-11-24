using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private MovementScript movement;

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

        if (movement == null)
            movement = GetComponent<MovementScript>();

        if (animator != null)
            animator.applyRootMotion = false;

        movement.OnJump += TriggerJump;
    }

    private void Update()
    {
        if (animator == null || movement == null)
            return;

        animator.SetFloat(SpeedHash, movement.GetVelocityMagnitube());
        animator.SetBool(IsGroundedHash, movement.IsGrounded());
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
}