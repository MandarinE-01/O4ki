using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementScript : MonoBehaviour
{
    public float speed = 1.6f; //Скорость игрока
    CharacterController Controller;
    public float jumpHeight = 1f; // Желаемая высота прыжка в метрах
    [HideInInspector] public float gravity = -9.81f; // Гравитация для игрока

    public float rotationPlayer = 0.1f;
    public Transform CameraMain; //Камера

    Vector3 _velocity;
    float _rotationVelocity;
    float _baseSpeed;
    Coroutine _speedBoostRoutine;

    // Start is called before the first frame update
    void Start()
    {
        //Блокрируем курсор для управления камерой
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Controller = GetComponent<CharacterController>();
        _baseSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        //Гравитация и прыжок
        if (Controller.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        if (Input.GetKeyDown(KeyCode.Space) && Controller.isGrounded)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        _velocity.y += gravity * Time.deltaTime;
        Controller.Move(_velocity * Time.deltaTime);

        Vector3 inputDir = new Vector3(x, 0f, z);

        if (inputDir.magnitude > 0.01f && CameraMain != null)
        {
            Vector3 camForward = CameraMain.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = CameraMain.right;
            camRight.y = 0f;
            camRight.Normalize();

            Vector3 moveDir = (camForward * z + camRight * x).normalized;

            float targetAngle = Mathf.Atan2(moveDir.x, moveDir.z) * Mathf.Rad2Deg;

            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref _rotationVelocity,
                rotationPlayer
            );

            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Controller.Move(moveDir * speed * Time.deltaTime);
        }

    }

    public void ApplySpeedMnozitel(float mnozitel, float duration)
    {
        if (_speedBoostRoutine != null)
        {
            StopCoroutine(_speedBoostRoutine);
        }
        _speedBoostRoutine = StartCoroutine(SpeedBoostCoroutine(mnozitel, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float mnozitel, float duration)
    {
        speed = _baseSpeed * mnozitel;
        yield return new WaitForSeconds(duration);
        speed = _baseSpeed;
        _speedBoostRoutine = null;
    }
}
