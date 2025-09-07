using UnityEngine;

public class PaddleController : MonoBehaviour
{
    float paddleSpeed = 5f; // Speed of paddle movement, adjustable in Inspector
    float minX, maxX; // World coordinates for paddle movement boundaries

    void Start()
    {
        // Calculate screen boundaries in world coordinates based on camera viewport.
        // This ensures the paddle stays within the visible game area across different screen sizes.
        // The 'extents.x' gives half the width of the sprite.
        Camera gameCamera = Camera.main;

        float halfPaddleWidth = GetComponent<SpriteRenderer>().bounds.extents.x;

        // ViewportToWorldPoint(0,0,Z) gives bottom-left corner of the camera's view in world space.
        // ViewportToWorldPoint(1,0,Z) gives bottom-right corner.
        // We use transform.position.z - gameCamera.transform.position.z for the Z-depth
        // to ensure the world point is on the same plane as the paddle.
        minX = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z - gameCamera.transform.position.z)).x + halfPaddleWidth;
        maxX = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, transform.position.z - gameCamera.transform.position.z)).x - halfPaddleWidth;
    }

    void Update()
    {
        // Handle touch input for mobile devices
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved) // Only move if finger is dragging
            {
                // Convert touch screen position to world coordinates
                Vector3 touchWorldPos = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, transform.position.z - Camera.main.transform.position.z));

                // Move paddle to the touch's X position, clamped within defined screen bounds
                float targetX = Mathf.Clamp(touchWorldPos.x, minX, maxX);
                transform.position = new Vector2(targetX, transform.position.y);
            }
        }
        // Optional: Keyboard input for testing within the Unity Editor
#if UNITY_EDITOR
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector2 paddlePosition = transform.position;
        paddlePosition.x += horizontalInput * paddleSpeed * Time.deltaTime;
        paddlePosition.x = Mathf.Clamp(paddlePosition.x, minX, maxX); // Clamp movement
        transform.position = paddlePosition;
#endif
    }
}