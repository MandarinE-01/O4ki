using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MovementScript : MonoBehaviour
{
    public static MovementScript Instance { get; private set; }


    public event Action OnJump;
    public event Action<float> OnLanding;
    public event Action OnSpeedEffectEnded;
    public event Action OnGravityEffectEnded;
    public event Action OnScaleEffectEnded;
    public event Action OnDie;

    [field: SerializeField] public float speed { get; private set; } = 1.6f; //Скорость игрока
    [SerializeField] private float jumpHeight = 1f; // Желаемая высота прыжка в метрах
    [SerializeField] private float gravity = -9.81f; // Гравитация для игрока
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private LayerMask PotolokMask;

    [SerializeField] private float rotationPlayer = 0.1f;
    [SerializeField] private Transform CameraMain;
    [SerializeField] PlayerAnimationController PlayerAnimController;
    [SerializeField] float deathFallDistance = 5f;
    [SerializeField] bool dieDuringGravityEffect = false;
    [SerializeField] private float slowFallDistance = 0.5f;
    [SerializeField] private float slowDuration = 1f;
    [SerializeField, Range(0f, 1f)] private float slowFactor = 0.3f;
    [SerializeField] private GameObject cutscene;
    [Header("Партиклы Симбиоза")]
    [SerializeField] private ParticleSystem PlayerParticleSystemGreen;
    [SerializeField] private ParticleSystem PlayerParticleSystemBlue;
    [SerializeField] private ParticleSystem PlayerParticleSystemPurple;

    bool _wasGrounded = false;
    float _landingLockTimer = 0f;
    private Vector3 _velocity;
    private Vector2 _moveVelocity;
    private float _rotationVelocity;
    private float _baseSpeed;
    private float _baseGravity;
    private Coroutine _speedBoostRoutine;
    private Coroutine _gravityRoutine;
    private CharacterController Controller;
    Coroutine _scaleRoutine;
    Vector3 _baseScale;
    bool _Dead;
    float _airPeakY;

    float _speedEffectEndTime, _speedEffectDuration;
    float _gravityEffectEndTime, _gravityEffectDuration;
    float _scaleEffectEndTime, _scaleEffectDuration;

    private static readonly int Spore1AmountId = Shader.PropertyToID("_Spore1Amount");
    private static readonly int Spore2AmountId = Shader.PropertyToID("_Spore2Amount");
    private static readonly int Spore3AmountId = Shader.PropertyToID("_Spore3Amount");
    [SerializeField, Min(0f)] private float sporeTransitionDuration = 0.35f;
    private readonly Dictionary<int, float> _sporeAmounts = new Dictionary<int, float>();
    private readonly Dictionary<int, Coroutine> _sporeAnimations = new Dictionary<int, Coroutine>();
    private const int GravitySporeMask = 1;
    private const int SpeedSporeMask = 2;
    private const int ScaleSporeMask = 4;

    private struct SporeMaterialTarget
    {
        public Renderer Renderer;
        public int PropertyMask;
    }

    private readonly List<SporeMaterialTarget> _sporeMaterialTargets = new List<SporeMaterialTarget>();
    private MaterialPropertyBlock _sporePropertyBlock;

    public UnityEvent onSpawn;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CacheSporeMaterials();
    }

    private void CacheSporeMaterials()
    {
        _sporePropertyBlock = new MaterialPropertyBlock();
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer targetRenderer in renderers)
        {
            int propertyMask = 0;
            foreach (Material material in targetRenderer.sharedMaterials)
            {
                if (material == null)
                    continue;

                if (material.HasProperty(Spore1AmountId)) propertyMask |= GravitySporeMask;
                if (material.HasProperty(Spore2AmountId)) propertyMask |= SpeedSporeMask;
                if (material.HasProperty(Spore3AmountId)) propertyMask |= ScaleSporeMask;
            }

            if (propertyMask != 0)
            {
                _sporeMaterialTargets.Add(new SporeMaterialTarget
                {
                    Renderer = targetRenderer,
                    PropertyMask = propertyMask
                });
            }
        }

        SetSporeAmount(GravitySporeMask, Spore1AmountId, 0f);
        SetSporeAmount(SpeedSporeMask, Spore2AmountId, 0f);
        SetSporeAmount(ScaleSporeMask, Spore3AmountId, 0f);

        if (_sporeMaterialTargets.Count == 0)
            Debug.LogWarning("No player materials expose the FadeShader Spore Amount properties. Assign FadeShader to a player material to show symbiosis spores.", this);
    }

    private void SetSporeAmount(int propertyMask, int propertyId, float amount)
    {
        _sporeAmounts[propertyId] = amount;
        foreach (SporeMaterialTarget target in _sporeMaterialTargets)
        {
            if ((target.PropertyMask & propertyMask) == 0 || target.Renderer == null)
                continue;

            target.Renderer.GetPropertyBlock(_sporePropertyBlock);
            _sporePropertyBlock.SetFloat(propertyId, amount);
            target.Renderer.SetPropertyBlock(_sporePropertyBlock);
        }
    }

    private void AnimateSporeAmount(int propertyMask, int propertyId, float targetAmount)
    {
        if (_sporeAnimations.TryGetValue(propertyId, out Coroutine currentAnimation))
        {
            StopCoroutine(currentAnimation);
        }

        float startAmount = _sporeAmounts.TryGetValue(propertyId, out float currentAmount) ? currentAmount : 0f;
        if (sporeTransitionDuration <= 0f)
        {
            SetSporeAmount(propertyMask, propertyId, targetAmount);
            _sporeAnimations.Remove(propertyId);
            return;
        }

        _sporeAnimations[propertyId] = StartCoroutine(AnimateSporeAmountCoroutine(
            propertyMask, propertyId, startAmount, targetAmount));
    }

    private IEnumerator AnimateSporeAmountCoroutine(int propertyMask, int propertyId, float startAmount, float targetAmount)
    {
        float elapsed = 0f;
        while (elapsed < sporeTransitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / sporeTransitionDuration);
            t = t * t * (3f - 2f * t);
            SetSporeAmount(propertyMask, propertyId, Mathf.Lerp(startAmount, targetAmount, t));
            yield return null;
        }

        SetSporeAmount(propertyMask, propertyId, targetAmount);
        _sporeAnimations.Remove(propertyId);
    }

    private static void PlayEffectParticles(ParticleSystem particleSystem)
    {
        if (particleSystem == null)
            return;

        particleSystem.Clear(true);
        particleSystem.Play(true);
    }

    private static void StopEffectParticles(ParticleSystem particleSystem)
    {
        if (particleSystem != null)
            particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Controller = GetComponent<CharacterController>();
        _baseSpeed = speed;
        _baseGravity = gravity;
        _baseScale = transform.localScale;

        _airPeakY = transform.position.y;

        if (CheckpointManager.HasSavedGame())
        {
            if (cutscene != null)
                cutscene.SetActive(false);
            Vector3 spawnPos = CheckpointManager.GetSpawnPosition();
            TeleportPlayer(spawnPos, transform.rotation); // Вращение можно тоже сохранить, если нужно
        }

        TriggerSpawn();
    }

    void Update()
    {
        if (_Dead) return;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        float impactVelocity = _velocity.y;
        bool isGroundedNow = Controller.isGrounded;

        if (!isGroundedNow && transform.position.y > _airPeakY)
            _airPeakY = transform.position.y;

        if (isGroundedNow && !_wasGrounded)
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.StopWind(gameObject);

            float fallDistance = _airPeakY - transform.position.y;
            bool canDie = dieDuringGravityEffect || _gravityRoutine == null;

            Debug.Log($"Приземление: падение {fallDistance:F2}м, canDie={canDie}");

            if (fallDistance >= deathFallDistance && canDie)
            {
                Die($"Упал с высоты {fallDistance:F1}м");
                return;
            }

            if (fallDistance >= slowFallDistance)
            {
                _landingLockTimer = slowDuration;
                OnLanding?.Invoke(fallDistance);
                Debug.Log($"Замедление {slowDuration}с (упал на {fallDistance:F2}м)");
            }
        }
        else if(!isGroundedNow && _wasGrounded)
        {
            _airPeakY = transform.position.y;
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayWind(gameObject);
        }
        if (SoundManager.Instance != null)
            SoundManager.Instance.SetFallSpeed(-_velocity.y);
        _wasGrounded = isGroundedNow;

        float movementMultiplier = 1f;
        if (_landingLockTimer > 0f)
        {
            _landingLockTimer -= Time.deltaTime;
            movementMultiplier = slowFactor;
        }

        //Гравитация и прыжок
        if (Controller.isGrounded && _velocity.y < 0f)
        {
            _velocity.y = -2f;
        }

        if (Input.GetKeyDown(KeyCode.Space) && Controller.isGrounded && _landingLockTimer <= 0f)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * _baseGravity);
            //_velocity.y = -2f;
            OnJump?.Invoke();
        }

        /*if (Controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * _baseGravity);
        }*/

        _velocity.y += gravity * Time.deltaTime;

        Vector3 moveDir = new Vector3(x, 0f, z);

        if (moveDir.magnitude > 0.001f && CameraMain != null)
        {
            Vector3 camForward = CameraMain.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = CameraMain.right;
            camRight.y = 0f;
            camRight.Normalize();

            moveDir = camForward * z + camRight * x;
            if (moveDir.magnitude > 1f) moveDir.Normalize();

            Vector3 lookDir = moveDir.normalized;
            float targetAngle = Mathf.Atan2(lookDir.x, lookDir.z) * Mathf.Rad2Deg;

            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _rotationVelocity, rotationPlayer);

            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }

        Vector3 totalVelocity = moveDir * (speed * movementMultiplier) + new Vector3(0f, _velocity.y, 0f);
        Controller.Move(totalVelocity * Time.deltaTime);
        _moveVelocity = new Vector2(totalVelocity.x, totalVelocity.z);
    }

    public void ApplySpeedMnozitel(float mnozitel, float duration)
    {
        AnimateSporeAmount(SpeedSporeMask, Spore2AmountId, 1f);
        if (_speedBoostRoutine != null)
        {
            StopCoroutine(_speedBoostRoutine);
        }

        PlayEffectParticles(PlayerParticleSystemGreen); // <--- ДОБАВИТЬ СЮДА

        CameraEffects camEffects = GetComponent<CameraEffects>();
        if (camEffects != null)
        {
            camEffects.ActivateVisualEffects(duration);
        }

        _speedEffectDuration = duration;
        _speedEffectEndTime = Time.time + duration;

        _speedBoostRoutine = StartCoroutine(SpeedBoostCoroutine(mnozitel, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float mnozitel, float duration)
    {
        speed = _baseSpeed * mnozitel;
        yield return new WaitForSeconds(duration);
        speed = _baseSpeed;
        _speedEffectDuration = 0f;
        _speedBoostRoutine = null;

        StopEffectParticles(PlayerParticleSystemGreen); // <--- ДОБАВИТЬ СЮДА

        AnimateSporeAmount(SpeedSporeMask, Spore2AmountId, 0f);
        OnSpeedEffectEnded?.Invoke();
    }

    public void ApplyGravityEffect(float floatGravity, float fastFallGravity, float heightThreshold, float duration)
    {
        AnimateSporeAmount(GravitySporeMask, Spore1AmountId, 1f);
        if (_gravityRoutine != null)
            StopCoroutine(_gravityRoutine);

        PlayEffectParticles(PlayerParticleSystemBlue); // <--- ДОБАВИТЬ СЮДА

        CameraEffects camEffects = GetComponent<CameraEffects>();
        if (camEffects != null)
        {
            camEffects.ActivateVisualEffects(duration);
        }

        _gravityEffectDuration = duration;
        _gravityEffectEndTime = Time.time + duration;

        _gravityRoutine = StartCoroutine(
            GravityEffectCoroutine(floatGravity, fastFallGravity, heightThreshold, duration));
    }

    private IEnumerator GravityEffectCoroutine(float floatGravity, float fastFallGravity, float heightThreshold, float duration)
    {
        float startY = transform.position.y;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            bool isFalling = _velocity.y < 0f;
            bool isAboveThreshold = transform.position.y > startY + heightThreshold;

            gravity = (isFalling && isAboveThreshold) ? fastFallGravity : floatGravity;

            elapsed += Time.deltaTime;
            yield return null;
        }

        gravity = _baseGravity;
        _gravityEffectDuration = 0f;
        _gravityRoutine = null;
        StopEffectParticles(PlayerParticleSystemBlue);
        if (PlayerParticleSystemBlue != null) PlayerParticleSystemBlue.Stop(); // <--- ДОБАВИТЬ СЮДА

        AnimateSporeAmount(GravitySporeMask, Spore1AmountId, 0f);
        OnGravityEffectEnded?.Invoke();
    }

    public void ApplyScaleEffect(float Mnozitel, float duration)
    {
        AnimateSporeAmount(ScaleSporeMask, Spore3AmountId, 1f);
        if (_scaleRoutine != null) StopCoroutine(_scaleRoutine);

        PlayEffectParticles(PlayerParticleSystemPurple); // <--- ДОБАВИТЬ СЮДА

        CameraEffects camEffects = GetComponent<CameraEffects>();
        if (camEffects != null)
        {
            camEffects.ActivateVisualEffects(duration);
        }

        _scaleEffectDuration = 0f;
        _scaleEffectEndTime = 0f;

        _scaleRoutine = StartCoroutine(ScaleCoroutine(Mnozitel, duration));
    }

    private IEnumerator ScaleCoroutine(float mult, float dur)
    {
        Vector3 targetScale = _baseScale * mult;
        Vector3 startScale = transform.localScale;
        float Stime = 0f;

        while (Stime < 1f)
        {
            Stime += Time.deltaTime / 0.3f; // 0.3 сек на анимацию сжатия
            transform.localScale = Vector3.Lerp(startScale, targetScale, Stime);
            yield return null;
        }
        transform.localScale = targetScale;

        _scaleEffectDuration = dur;
        _scaleEffectEndTime = Time.time + dur;
        yield return new WaitForSeconds(dur);

        _scaleEffectDuration = 0f;
        Stime = 0f;
        startScale = transform.localScale;

        if (!HasRoomAbove(_baseScale))
        {
            StopEffectParticles(PlayerParticleSystemPurple);
            Die("Игрок застрял");
            AnimateSporeAmount(ScaleSporeMask, Spore3AmountId, 0f);
            _scaleRoutine = null;
            yield break;
        }

        while (Stime < 1f)
        {
            Stime += Time.deltaTime / 0.3f;
            transform.localScale = Vector3.Lerp(startScale, _baseScale, Stime);
            yield return null;
        }
        transform.localScale = _baseScale;
        _scaleRoutine = null;
        StopEffectParticles(PlayerParticleSystemPurple);
        AnimateSporeAmount(ScaleSporeMask, Spore3AmountId, 0f);
        OnScaleEffectEnded?.Invoke();
    }

    bool HasRoomAbove(Vector3 targetScale)
    {
        float currentHeadY = transform.position.y + (Controller.center.y + Controller.height * 0.5f) * transform.localScale.y;

        float futureHeadY = transform.position.y + (Controller.center.y + Controller.height * 0.5f) * targetScale.y;

        float dist = futureHeadY - currentHeadY;

        float radius = Controller.radius * Mathf.Max(targetScale.x, targetScale.z) * 0.9f;

        Vector3 origin = new Vector3(
            transform.position.x,
            currentHeadY - 0.05f,
            transform.position.z);

        return !Physics.SphereCast(origin, radius, Vector3.up, out _, dist + 0.1f, PotolokMask, QueryTriggerInteraction.Ignore);
    }

    public void Die(string reason)
    {
        if (_Dead) return;
        _Dead = true;

        Debug.Log($"Игрок погиб: {reason}");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        OnDie?.Invoke();
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopWind(gameObject);
            SoundManager.Instance.PlayDie(gameObject);
        }
        if (PlayerAnimController != null) PlayerAnimController.TriggerDeath();
    }

    public bool IsGrounded() => Controller.isGrounded;
    public float GetVelocityMagnitube() => _moveVelocity.magnitude;

    public float SpeedEffectProgress
    {
        get
        {
            if (_speedEffectDuration <= 0f) return 0f;
            return Mathf.Clamp01((_speedEffectEndTime - Time.time) / _speedEffectDuration);
        }
    }

    public float GravityEffectProgress
    {
        get
        {
            if (_gravityEffectDuration <= 0f) return 0f;
            return Mathf.Clamp01((_gravityEffectEndTime - Time.time) / _gravityEffectDuration);
        }
    }

    public float ScaleEffectProgress
    {
        get
        {
            if (_scaleEffectDuration <= 0f) return 0f;
            return Mathf.Clamp01((_scaleEffectEndTime - Time.time) / _scaleEffectDuration);
        }
    }

    void TeleportPlayer(Vector3 pos, Quaternion rot)
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        transform.position = pos;
        transform.rotation = rot;

        if (cc != null) cc.enabled = true;

        Debug.Log($"{name}: Игрок заспавнился");
    }

    public void TriggerSpawn()
    {
        onSpawn?.Invoke();
    }
}
