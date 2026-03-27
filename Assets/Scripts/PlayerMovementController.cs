using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
public class PlayerTPSController : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private PlayerMovementSettingsSO settings;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Camera Rig")]
    [SerializeField] private Transform cameraRig;
    [SerializeField] private Transform cameraPivot;

    private CharacterController controller;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool isSprinting;

    private float verticalVelocity;
    private float cameraYaw;
    private float cameraPitch;

    private static readonly int MoveAmountHash = Animator.StringToHash("MoveAmount");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");

    public bool MovementLocked { get; private set; }


    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        animator.applyRootMotion = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
        if (lookAction != null) lookAction.action.Enable();
        if (jumpAction != null) jumpAction.action.Enable();
        if (sprintAction != null) sprintAction.action.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null) moveAction.action.Disable();
        if (lookAction != null) lookAction.action.Disable();
        if (jumpAction != null) jumpAction.action.Disable();
        if (sprintAction != null) sprintAction.action.Disable();
    }

    public void SetMovementLocked(bool locked)
    {
        MovementLocked = locked;
    }

    private void Update()
    {
        ReadInput();

        UpdateCamera();

        if (MovementLocked)
        {
            animator.SetFloat(MoveAmountHash, 0f);
            return;
        }

        UpdateAnimatorParameters();
        HandleJumpAndGravity();
    }

    private void LateUpdate()
    {
        FollowCameraRig();
    }

    private void ReadInput()
    {
        moveInput = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        lookInput = lookAction != null ? lookAction.action.ReadValue<Vector2>() : Vector2.zero;
        isSprinting = sprintAction != null && sprintAction.action.IsPressed();
    }

    private void UpdateCamera()
    {
        cameraYaw += lookInput.x * settings.lookSensitivity;
        cameraPitch -= lookInput.y * settings.lookSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, settings.minPitch, settings.maxPitch);

        if (cameraRig != null)
            cameraRig.rotation = Quaternion.Euler(0f, cameraYaw, 0f);

        if (cameraPivot != null)
            cameraPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void FollowCameraRig()
    {
        if (cameraRig == null) return;

        Vector3 targetPosition = transform.position + settings.cameraFollowOffset;
        cameraRig.position = Vector3.Lerp(
            cameraRig.position,
            targetPosition,
            settings.cameraFollowSpeed * Time.deltaTime
        );
    }

    private void UpdateAnimatorParameters()
    {
        bool hasMoveInput = moveInput.sqrMagnitude > 0.01f;

        float targetMoveAmount = 0f;
        if (hasMoveInput)
            targetMoveAmount = isSprinting ? 1f : 0.5f;

        animator.SetFloat(MoveAmountHash, targetMoveAmount, 0.1f, Time.deltaTime);
        animator.SetBool(IsGroundedHash, controller.isGrounded);

        if (hasMoveInput)
        {
            Vector3 moveDirection = GetCameraRelativeMoveDirection(moveInput);

            if (moveDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    settings.rotationSpeed * Time.deltaTime
                );
            }
        }
    }

    private void HandleJumpAndGravity()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = settings.groundStickForce;
        }

        if (jumpAction != null && jumpAction.action.WasPressedThisFrame() && controller.isGrounded)
        {
            verticalVelocity = Mathf.Sqrt(settings.jumpHeight * -2f * settings.gravity);
            animator.SetTrigger(JumpHash);
        }

        verticalVelocity += settings.gravity * Time.deltaTime;
    }

    private void OnAnimatorMove()
    {
        if (controller == null || animator == null) return;

        // Vault sýrasýnda movement TPS scriptte uygulanmaz
        if (MovementLocked)
            return;

        Vector3 rootMotion = controller.isGrounded ? animator.deltaPosition : Vector3.zero;
        rootMotion.y = 0f;

        Vector3 verticalMotion = Vector3.up * verticalVelocity * Time.deltaTime;

        controller.Move(rootMotion + verticalMotion);
    }

    private Vector3 GetCameraRelativeMoveDirection(Vector2 input)
    {
        Transform reference = cameraRig != null ? cameraRig : transform;

        Vector3 forward = reference.forward;
        Vector3 right = reference.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.y + right * input.x;

        if (direction.sqrMagnitude > 1f)
            direction.Normalize();

        return direction;
    }


    public void ClearInput()
    {
        moveInput = Vector2.zero;
    }

    public void ResetVelocity()
    {
        verticalVelocity = 0f;
    }
}