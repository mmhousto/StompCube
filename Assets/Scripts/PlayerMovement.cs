using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public float speed, rotationSpeed;
    public float jumpForce;
    public bool isJumping;
    public bool isGrounded = true;
    private float xInput, yInput;
    private Rigidbody rb;
    private float jumpDelay = 0.75f;
    private float jumpTime = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        GetPlayerInput();

        RotatePlayer();

        LevelPlayer();

        if(jumpTime > 0)
        {
            jumpTime -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        MovePlayer();

        Jump();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground") && isGrounded != true)
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            isGrounded = false;
        }
    }

    private void GetPlayerInput()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");
        isJumping = Input.GetButton("Jump");
    }

    private void MovePlayer()
    {
        rb.AddForce(yInput * transform.forward * speed); // Moves player forward/backward
    }

    private void Jump()
    {
        if (isJumping && isGrounded && jumpTime <= 0)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isJumping = false;
            isGrounded = false;
            jumpTime = jumpDelay;
        }

    }

    private void LevelPlayer()
    {
        //transform.localRotation = Quaternion.Lerp(transform.localRotation, new Quaternion(0, transform.localRotation.y, 0, 0), 0.2f);
        Vector3 currentRotation = transform.localEulerAngles;

        Quaternion targetRotation = Quaternion.Euler(0, currentRotation.y, 0);

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            targetRotation,
            5f * Time.deltaTime
        );
    }

    private void RotatePlayer()
    {
        transform.Rotate(Vector3.up, xInput * rotationSpeed * Time.deltaTime); // ROTATES PLAYER
    }
}
