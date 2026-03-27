using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovementRootMotion : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 4f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float vaultCheckDistance = 1f;
    [SerializeField] private float vaultCheckHeight = 1f;

    private Vector2 moveInput;
    private bool isRunning;
    private bool isVaulting;

    
    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext ctx)
    {
        isRunning = ctx.ReadValueAsButton();
    }

    private void Update()
    {
        if (isVaulting)
            return;

        
        Vector3 inputDirection = new Vector3(moveInput.x, 0f, moveInput.y);

        
        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        float targetSpeed = inputDirection.magnitude * currentSpeed;
        animator.SetFloat("Speed", targetSpeed);

        
        if (inputDirection.magnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(inputDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
        }

        
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            TryVault();
    }

    private void TryVault()
    {
        Vector3 origin = transform.position + Vector3.up * vaultCheckHeight;
        Vector3 direction = transform.forward;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, vaultCheckDistance, obstacleLayer))
        {
            isVaulting = true;
            animator.CrossFadeInFixedTime("Vault", 0.1f);
        }
    }

    public void OnVaultEnd()
    {
        isVaulting = false;
    }
}