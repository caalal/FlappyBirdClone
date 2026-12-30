using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public SceneController sceneController;
    public float velocity = 1;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * velocity;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        sceneController.gameOver();
        Debug.Log(collision.gameObject.name);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
    }
}
