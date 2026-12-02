using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private bool isGrounded;
    private Rigidbody2D rb2;
    private Vector2 moveInput;
    private Vector2 screenBoundary;
    [SerializeField] private ContactFilter2D groundfilter;

    [SerializeField] float moveSpeed = 3f;
    [SerializeField] float jumpForce = 5f;

    float targetAngle;





    void Start()
    {
        rb2 = GetComponent<Rigidbody2D>();
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        Jump();
    }
    void Update()
    {
        rb2.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb2.linearVelocity.y);
    }
    private void FixedUpdate()
    {
        isGrounded = rb2.IsTouching(groundfilter);
        Debug.Log(isGrounded);
    }
    private void Jump()
    {
        if (isGrounded)
        {
            rb2.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Water"))
        {
            moveSpeed = 3f;
        }
        else if (!collision.gameObject.CompareTag("Water"))
        {
            moveSpeed = 6f;
        }
    }

}
    



