using UnityEngine;

public class Ball : MonoBehaviour
{
    float initialBallSpeed = 0f; // Initial and constant speed of the ball
    Rigidbody2D rb;
    bool hasStarted = false;
    public GameObject paddle;// Flag to ensure the ball launches only once

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Essential for a brick breaker ball: no gravity, no rotational drag
        rb.gravityScale = 0;
        rb.angularDrag = 0;
        transform.position = paddle.transform.position;
    }

    void Update()
    {
        // Launch ball on the first touch (for mobile)
        if (!hasStarted && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended)
        {
            LaunchBall();
        }
        // Optional: Launch ball on mouse click for testing in the Unity Editor
#if UNITY_EDITOR
        if (!hasStarted && Input.GetMouseButtonDown(0))
        {
            LaunchBall();
        }
#endif
        if(!hasStarted)
        {
            transform.position = Vector3.Lerp(transform.position, paddle.transform.position, 5.0f * Time.deltaTime);
        }
    }

    void LaunchBall()
    {
        hasStarted = true;
        initialBallSpeed = 5f;
        // Apply an initial force to the ball to get it moving.
        // A diagonal force (e.g., positive X, positive Y) is typical.
        rb.AddForce(new Vector2(initialBallSpeed, initialBallSpeed), ForceMode2D.Impulse);
        // ForceMode2D.Impulse applies an instant force, suitable for a "kick-off"
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // After any collision, re-normalize velocity to maintain constant speed.
        // This prevents the ball from speeding up or slowing down due to multiple collisions.
        Vector2 velocity = rb.velocity;
        Vector2 direction = velocity.normalized;
        rb.velocity = direction * initialBallSpeed;

        // Optional: Add a slight random perturbation to the ball's direction after bounce.
        // This helps prevent repetitive bounce patterns and makes the game less predictable.
        Vector2 randomPerturbation = new Vector2(Random.Range(-0.1f, 0.1f), Random.Range(-0.1f, 0.1f));
        rb.velocity += randomPerturbation;
        rb.velocity = rb.velocity.normalized * initialBallSpeed; // Re-normalize after perturbation
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        initialBallSpeed = 0f;
        transform.position = new Vector3(0f,-4f,0f);
        paddle.transform.position = new Vector3(0f, -4f, 0f);
        hasStarted = false;
        // Check if the ball hits the "GameOver" trigger wall
        if (other.CompareTag("GameOver"))
        {
            GameManager.Instance.GameOver(); // Call the GameOver method in GameManager
        }
    }
}