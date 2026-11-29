using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    //private SpriteRenderer sr;
    public float jumpForce = 5f;
    public float speed = 10f;
    private float hor; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = 1;
        rb.useAutoMass = true;
        rb.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        // returns a -1, 0, or 1 value based on direction
        hor = Input.GetAxisRaw("Horizontal");

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(hor * speed, rb.linearVelocity.y);
    }
}
