using UnityEngine;

public class Brick : MonoBehaviour
{
    public int scoreValue = 10; // Points awarded for destroying this brick
    public GameObject powerUpPrefab; // Optional: Assign a power-up prefab in the Inspector
    // Restrict value between 0 and 1 for easy adjustment
    public float powerUpDropChance = 0.2f; // 20% chance to drop a power-up

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the colliding object is the ball (assuming the ball has the "Ball" tag)
        if (collision.gameObject.CompareTag("Ball"))
        {
            // Notify the GameManager to update the score
            GameManager.Instance.AddScore(scoreValue);

            // Implement a chance for a power-up to drop
            if (powerUpPrefab != null && Random.value < powerUpDropChance)
            {
                Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
            }

            // Notify the GameManager that a brick has been destroyed
            // This is crucial for tracking level completion
            GameManager.Instance.BrickDestroyed();

            Destroy(gameObject); // Destroy the brick GameObject
        }
    }
}