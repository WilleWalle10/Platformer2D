using System.Drawing;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int playerHealth = 2;
    [SerializeField] private float invincibilityTime = 1f;
    Collider2D body;
    private bool IsInvulnerable;
    private int startingHealth = 2;

    void Start()
    {
        startingHealth = playerHealth;
    }

    public void ResetHealth()
    {
        playerHealth = startingHealth;
    }

    public void ChangeHealth()
    {
        if (playerHealth <= 0)
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else if (!IsInvulnerable)
        {
            playerHealth--;
            IsInvulnerable = true;
            Invoke(nameof(CancelInvulnerability), invincibilityTime);
            Debug.Log(playerHealth);
        }
        

    }

    public void CancelInvulnerability()
    {
        IsInvulnerable = false;
    }
}

   
   