using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
   
    Collider2D feet;
    Collider2D body;
    void Start()
    {
        feet = GetComponent<CapsuleCollider2D>();
        body = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Lava") && body.IsTouchingLayers(LayerMask.GetMask("Lava")))
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else
            if (feet.IsTouchingLayers(LayerMask.GetMask("Enemy")) && collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject);
        }
        else if (body.IsTouchingLayers(LayerMask.GetMask("Enemy")))
        {
            FindAnyObjectByType<PlayerHealth>().ChangeHealth();
        }
       
    }   
}
