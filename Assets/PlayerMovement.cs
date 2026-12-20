using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{


    //https://www.youtube.com/watch?v=vcDaQy3wBeU
    // how fast
    public float moveSpeed;


    private Rigidbody2D rb;


    private float x, y;
    private Vector2 input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        GetInput();
    }

    private void FixedUpdate() {
        rb.linearVelocity = new Vector3(x * moveSpeed, y * moveSpeed);

    }



    private void GetInput() {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");



        input = new Vector2(x, y);
        input.Normalize();
    }

    public Vector2 GetPlayerPosition() {
        return rb.position;

        
    }
}
