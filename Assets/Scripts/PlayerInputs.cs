using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public GameObject player;
    public Rigidbody rb;
    private Vector2 moveInput;
    public bool isGrounded = false;
    private float moveSpeed = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    
    private void OnCollisionExit(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    public void OnJump(InputValue value)
    {
        if(value.isPressed && isGrounded == true)
        {
            rb.AddForce(new Vector3(0, 300, 0));
        }
    }
}
