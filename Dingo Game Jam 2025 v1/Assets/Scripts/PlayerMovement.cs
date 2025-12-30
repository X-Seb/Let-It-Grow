using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")] [SerializeField] private float moveSpeed;
    private float origMoveSpeed;
    [SerializeField] private float wallrunSpeed;
    [SerializeField] private float dashSpeed;
    [SerializeField] private Transform orientation;
    [SerializeField] private float groundDrag;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private Transform groundCheck;

    [Header("Keybinds")] [SerializeField] private KeyCode jumpKey = KeyCode.Space;

    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpCooldown;
    [SerializeField] private float airMultiplier;

    [Header("References")] [SerializeField]
    private AudioSource jumpingAudioSource;
    [SerializeField] private AudioSource playerWalkingAudioSource;

    [SerializeField] private AudioClip jumpAudioClip;
    public enum MovementState
    {
        WallRunning,
        Dashing
    }

    private MovementState state = MovementState.WallRunning;

    public bool wallrunning = false;
    public bool dashing = false;

    private bool readyToJump = true;

    private bool isGrounded;
    private float horizontalInput;
    private float verticalInput;

    private Vector3 moveDirection;

    [SerializeField] private Rigidbody rb;

    private void Awake()
    {
        origMoveSpeed = moveSpeed;
    }

    public bool IsPlayerGrounded()
    {
        return isGrounded;
    }
    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        rb.linearDamping = isGrounded ? groundDrag : 0;

        if (Input.GetKey(jumpKey) && isGrounded && readyToJump)
        {
            jumpingAudioSource.PlayOneShot(jumpAudioClip);
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MovePlayer()
    {
        if (wallrunning)
        {
            moveSpeed = wallrunSpeed;
        }
        else
        {
            moveSpeed = origMoveSpeed;
            rb.useGravity = true;
        }
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        
        if (moveDirection.magnitude > 0.1f && isGrounded)
        {
            if (!playerWalkingAudioSource.isPlaying)
            {
                playerWalkingAudioSource.pitch = Random.Range(0.7f, 1.2f);
                playerWalkingAudioSource.Play();
            }
        }
        else playerWalkingAudioSource.Stop();
        // rb.AddForce(moveDirection.normalized * (moveSpeed * 10f), ForceMode.Force);
        if (isGrounded) 
            rb.AddForce(moveDirection.normalized * (moveSpeed * 10f), ForceMode.Force);
        else
        {
            rb.AddForce(moveDirection.normalized * (moveSpeed * 10f * airMultiplier), ForceMode.Force);
        }
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitVel.x, rb.linearVelocity.y, limitVel.z);
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }

    private void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.1f, groundMask);
        
        MyInput();
        SpeedControl();
    }
}
