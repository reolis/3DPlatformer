using UnityEngine;

public class Movement : MonoBehaviour
{
    public GameObject player;
    Rigidbody rbPlayer;
    public Animator animator;
    public Transform cameraTransform;

    public static bool isRun = false;
    float speed = 5f;
    float jumpForce = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbPlayer = player.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (rbPlayer != null)
        {
            Move();
        }
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDir = forward * z + right * x;

        rbPlayer.linearVelocity = new Vector3(moveDir.x * speed, rbPlayer.linearVelocity.y, moveDir.z * speed);

        if (moveDir != Vector3.zero)
        {
            transform.forward = moveDir;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rbPlayer.linearVelocity = new Vector3(rbPlayer.linearVelocity.x, jumpForce, rbPlayer.linearVelocity.z);
        }

        if (Input.GetAxisRaw("Horizontal") != 0 || Input.GetAxisRaw("Vertical") != 0)
        {
            isRun = true;
        }
        else
        {
            isRun = false;
        }

        animator.SetBool("isRun", isRun);
    }
}
