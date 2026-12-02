using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D rb2;
    [SerializeField] float moveSpeed = 3f;
    void Start()
    {
        rb2 = GetComponent<Rigidbody2D>();
    }

 
    void Update()
    {
        rb2.linearVelocityX = moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
       FlipHorizontalMovement();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        FlipHorizontalMovement();
    }

    private void FlipHorizontalMovement()
    {
        moveSpeed = -moveSpeed;
        transform.localScale = new Vector2(-transform.localScale.x, transform.localScale.y);
    }
    
}
