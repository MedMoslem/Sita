using UnityEngine;

public class PlayerComputerInteraction : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;

    [Header("Sprites")]
    public Sprite sittingSprite;

    [Header("Sitting Position")]
    public Transform sittingPosition;

    [Header("Game Manager")]
    public GameManagerCamera gameManagerCamera;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Vector2 movement;
    private bool isSitting = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (isSitting)
        {
            movement = Vector2.zero;

            if (Input.GetKeyDown(KeyCode.F))
            {
                StandUp();
            }

            return;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        if (isSitting)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = movement.normalized * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Computer"))
        {
            SitAtComputer();
        }
    }

    void SitAtComputer()
    {
        isSitting = true;

        rb.linearVelocity = Vector2.zero;

        if (animator != null)
        {
            animator.enabled = false;
        }

        if (sittingPosition != null)
        {
            transform.position = sittingPosition.position;
        }

        if (sittingSprite != null)
        {
            spriteRenderer.sprite = sittingSprite;
        }

        if (gameManagerCamera != null)
        {
            gameManagerCamera.ZoomToComputer();
        }
    }

    void StandUp()
    {
        isSitting = false;

        if (animator != null)
        {
            animator.enabled = true;
        }

        if (gameManagerCamera != null)
        {
            gameManagerCamera.ResetCamera();
        }
    }
}