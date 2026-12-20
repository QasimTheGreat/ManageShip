using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Asteroid : MonoBehaviour
{


    //https://www.youtube.com/watch?v=vcDaQy3wBeU
    // how fast
    public float speed;


    private Rigidbody2D arb;


    private float x, y;
    private Vector2 input;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        arb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void Update()
    {
        GetInput();
    }

    private void FixedUpdate()
    {
        arb.linearVelocity = new Vector3(x * speed, y * speed);

    }



    private void GetInput()
    {
        x = Input.GetAxisRaw("Horizontal");
        y = Input.GetAxisRaw("Vertical");



        input = new Vector2(x, y);
        input.Normalize();
    }

    public Vector2 GetPlayerPosition()
    {
        return arb.position;


    }
}
