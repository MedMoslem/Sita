using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal"); // Left / Right
        movement.y = Input.GetAxisRaw("Vertical");   // Up / Down
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * speed;
    }
}