using UnityEngine;

[CreateAssetMenu(fileName = "PlayerMovementSettings", menuName = "Game/Player Movement Settings")]
public class PlayerMovementSettingsSO : ScriptableObject
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float runSpeed = 7f;
    public float acceleration = 12f;
    public float rotationSpeed = 12f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;
    public float groundStickForce = -2f;

    [Header("Camera")]
    public Vector3 cameraFollowOffset = new Vector3(0f, 1.6f, 0f);
    public float lookSensitivity = 3f;
    public float cameraFollowSpeed = 20f;
    public float minPitch = -35f;
    public float maxPitch = 70f;
}