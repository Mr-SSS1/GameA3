using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceO : MonoBehaviour
{
    public GameManager gameManager;
    Rigidbody2D rb;
    
    float jumpForce = 0f;
    private void Awake()
    {
        gameManager.Load();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector2(rb.velocity.x,jumpForce);
            jumpForce += 1f;
        }
    }
}
