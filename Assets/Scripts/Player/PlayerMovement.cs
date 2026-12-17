using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;
    public float rayLength = 0.5f;
    public float rayOriginOffset;
    public bool isGrounded;
    public bool isJumping;
    public bool jumpUnlocked = false;
    private Rigidbody rb;
    private Vector3 moveDir;
    private Vector3 rayOriginPos;
    public Vector3 currentVelocity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rayOriginPos = new Vector3(0, rayOriginOffset, 0);
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = Physics.Raycast(transform.position + rayOriginPos, -transform.up, rayLength);

        Debug.DrawRay(transform.position + rayOriginPos, -transform.up * rayLength, Color.green);

        if (isGrounded)
        {
            Vector2 moveInput = IS_Manager.instance.inputs.Player.Move.ReadValue<Vector2>();
            Vector3 rawDir = new Vector3(moveInput.x, 0f, moveInput.y);

            moveDir = Quaternion.Euler(0f, Camera.main.transform.eulerAngles.y, 0f) * rawDir;

            if (IS_Manager.instance.inputs.Player.Jump.WasPressedThisFrame() && jumpUnlocked == true)
            {
                isJumping = true;
            }
        }
    }

    void FixedUpdate()
    {
        currentVelocity = moveDir * speed;
        rb.linearVelocity = new Vector3(currentVelocity.x, rb.linearVelocity.y, currentVelocity.z);

        if (isJumping)
        {
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
            isJumping = false;
        }
    }
}
