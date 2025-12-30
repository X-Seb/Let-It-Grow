using UnityEngine;

public class WallRunning : MonoBehaviour
{
    [Header("Wallrunning")] 
    [SerializeField] private LayerMask whatIsWall;
    [SerializeField] private LayerMask groundMask;

    [SerializeField] private float wallJumpUpForce;
    [SerializeField] private float wallJumpSideForce;
    [SerializeField] private float transitionTime;

    [SerializeField] private float wallRunForce;
    [SerializeField] private float maxWallRunTime;
    [SerializeField] private float cameraTilt;
    private float wallRunTimer;

    [Header("Input")] [SerializeField] private KeyCode jumpKey;
    private float horizontalInput;
    private float verticalInput;
    [Header("Direction")] [SerializeField] private float wallCheckDistance;
    [SerializeField] private float minJumpHeight;
    private RaycastHit leftWallHit;
    private RaycastHit rightWallHit;

    [Header("Refs")] [SerializeField] private Transform orientation;
    [SerializeField] private PlayerCam cam;
    private PlayerMovement pm;
    [SerializeField]
    private Rigidbody rb;

    private bool wallLeft, wallRight;

    [Header("Gravity")] [SerializeField] private bool useGravity;
    [SerializeField] private float gravityCounterForce;

    [Header("Exiting")] private bool exitingWall;
    [SerializeField] private float exitWallTime;
    private float exitWallTimer;
    private void Start()
    {
        pm = GetComponent<PlayerMovement>();
    }

    private void CheckForWall()
    {
        wallRight = Physics.Raycast(rb.transform.position, orientation.right,
            out rightWallHit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(rb.transform.position, -orientation.right,
            out leftWallHit, wallCheckDistance, whatIsWall);
        
    }

    private void Update()
    {
        CheckForWall();
        StateMachine();
    }

    private bool AboveGround()
    {
        return !pm.IsPlayerGrounded();
    }

    private void StateMachine()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        
        // state 1: wallrunning
        if ((wallLeft || wallRight) && verticalInput > 0 && AboveGround() && !exitingWall)
        {
            if (!pm.wallrunning)
                StartWallRun();
            
            if (Input.GetKeyDown(jumpKey)) WallJump();
        }
        else if (exitingWall)
        {
            if (pm.wallrunning) 
                StopWallRun();
            if (exitWallTimer > 0)
                exitWallTimer -= Time.deltaTime;

            if (exitWallTimer <= 0)
                exitingWall = false;
        }
        else
        {
            if (pm.wallrunning) StopWallRun();
        }
    }

    private void FixedUpdate()
    {
        if (pm.wallrunning)
            WallRunningMovement();
    }

    private void StartWallRun()
    {
        pm.wallrunning = true;
        wallRunTimer = maxWallRunTime;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        StopAllCoroutines();
        StartCoroutine(cam.DoFov(60f, 90f, 0.2f));
        if (wallLeft) StartCoroutine(cam.DoTilt(-cameraTilt, 0.2f));
        if (wallRight) StartCoroutine(cam.DoTilt(cameraTilt, 0.2f));
    }

    private void WallJump()
    {
        // Enter existing wall state
        exitingWall = true;
        exitWallTimer = exitWallTime;
        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;
        Vector3 forceToApply = transform.up * wallJumpUpForce + wallNormal * wallJumpSideForce;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        rb.AddForce(forceToApply, ForceMode.Impulse);
    }

    private void WallRunningMovement()
    {
        rb.useGravity = useGravity;
        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;
        Vector3 wallForward = Vector3.Cross(wallNormal, rb.transform.up);
        
        if ((orientation.forward - wallForward).magnitude > (orientation.forward + wallForward).magnitude)
        {
            wallForward *= -1;
        }
        
        rb.AddForce(wallForward * wallRunForce, ForceMode.Force);
        
        if (!(wallLeft && horizontalInput > 0) && !(wallRight && horizontalInput < 0))
            rb.AddForce(-wallNormal * 100, ForceMode.Force);
        
        if (useGravity) 
            rb.AddForce(transform.up * gravityCounterForce, ForceMode.Force);
    }

    private void StopWallRun()
    {
        pm.wallrunning = false;
        StartCoroutine(cam.DoFov(90f, 60f, transitionTime));
        StartCoroutine(cam.DoTilt(0, transitionTime));
    }
}
