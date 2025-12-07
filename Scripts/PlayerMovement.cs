using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance { get; private set; }
    [Header("Audio Clips")]
    public AudioClip walkClip;
    public AudioClip runClip;

    [Header("Movement Settings")]
    public float walkSpeed = 2.5f;
    public float runSpeed = 5f;
    public float rotationSpeed = 10f;

    [Header("References")]
    private Animator animator;

    private CharacterController controller;
    private Vector2 moveInput;

    [Header("Blend Settings")]
    public float smoothTime = 0.1f;
    private float currentSpeed;
    private float speedVelocity;

    [Header("Gravity Settings")]
    public float gravity = -9.81f;
    private Vector3 velocity;

    private Transform camTransform;

    [Header("Attack Settings")]
    public int attackIndex = 0; // 0, 1, 2 for combo attacks
    private float comboTimer = 0f; // Timer to reset combo

    [Header("Combat Settings")]
    public bool hasSword = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponent<Animator>();

        camTransform = Camera.main.transform; // get main camera
    }

    void Update()
    {
        if (GameManager.Instance.isGameRunning == false)
            return;

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsTag("SwordLocomotion"))
        {
            attackIndex = 0;
            animator.SetInteger("AttackIndex", 0);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            hasSword = !hasSword; // Toggle sword state
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && hasSword)
        {
            if (!stateInfo.IsTag("Attack")) // use a tag in Animator
            {
                animator.SetInteger("AttackIndex", attackIndex);
                animator.SetTrigger("AttackTrigger");

                attackIndex = (attackIndex + 1) % 1;
                comboTimer = 0f;
            }

        }


        // Convert input to camera-relative movement
        Vector3 inputDir = new Vector3(moveInput.x, 0, moveInput.y);
        Vector3 move = Vector3.zero;

        if (inputDir.magnitude >= 0.1f)
        {
            Vector3 camForward = camTransform.forward;
            camForward.y = 0f;
            camForward.Normalize();

            Vector3 camRight = camTransform.right;
            camRight.y = 0f;
            camRight.Normalize();

            move = camForward * moveInput.y + camRight * moveInput.x;
            move.Normalize();

            // Smooth rotation towards movement direction
            transform.forward = Vector3.Slerp(transform.forward, move, rotationSpeed * Time.deltaTime);
        }

        // Determine speed (walk/run)
        float targetMoveSpeed = (Keyboard.current.leftShiftKey.isPressed) ? runSpeed : walkSpeed;

        // Move the player horizontally
        controller.Move(move * targetMoveSpeed * Time.deltaTime);

        // Apply gravity
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f; // small downward force to stay grounded

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Update animator smoothly
        float targetAnimatorSpeed = (move.magnitude > 0.1f) ? ((Keyboard.current.leftShiftKey.isPressed) ? 1f : 0.5f) : 0f;
        currentSpeed = Mathf.SmoothDamp(currentSpeed, targetAnimatorSpeed, ref speedVelocity, smoothTime);
        animator.SetFloat("Speed", currentSpeed);
        animator.SetBool("HasSword", hasSword);
        HandleMovementSounds();
    }

    // Input System callback
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void HandleMovementSounds()
    {
        bool isMoving = moveInput.magnitude > 0.1f && controller.isGrounded;
        bool isRunning = Keyboard.current.leftShiftKey.isPressed;

        if (isMoving)
        {
            if (isRunning)
            {
                if (VolumeManager.Instance.playerSfxSource.clip != runClip)
                {
                    VolumeManager.Instance.playerSfxSource.clip = runClip;
                    VolumeManager.Instance.playerSfxSource.loop = true;
                    VolumeManager.Instance.playerSfxSource.Play();
                }
            }
            else
            {
                if (VolumeManager.Instance.playerSfxSource.clip != walkClip)
                {
                    VolumeManager.Instance.playerSfxSource.clip = walkClip;
                    VolumeManager.Instance.playerSfxSource.loop = true;
                    VolumeManager.Instance.playerSfxSource.Play();
                }
            }
        }
        else
        {
            if (VolumeManager.Instance.playerSfxSource.isPlaying)
            {
                VolumeManager.Instance.playerSfxSource.Stop();
            }
        }
    }

    public void PlayDeathAnimation()
    {
        animator.SetBool("HasSword", false);
        animator.SetTrigger("Die");
    }
}
