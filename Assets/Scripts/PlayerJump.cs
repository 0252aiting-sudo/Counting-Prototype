
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    public float jumpForce = 7f;
    public float forwardForce = 5f;

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Keyboard.current == null || !isGrounded)
            return;

        float direction = 0f;

        if (Keyboard.current.wKey.wasPressedThisFrame)
            direction = 1f;
        else if (Keyboard.current.sKey.wasPressedThisFrame)
            direction = -1f;

        if (direction != 0f)
        {
            Vector3 jumpDirection =
                Vector3.up * jumpForce +
                transform.forward * direction * forwardForce;

            rb.AddForce(jumpDirection, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
