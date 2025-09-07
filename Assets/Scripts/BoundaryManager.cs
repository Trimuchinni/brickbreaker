using UnityEngine;

public class BoundaryManager : MonoBehaviour
{
    // Assign these prefabs in the Inspector. They can be simple empty GameObjects with a SpriteRenderer
    // or just a BoxCollider2D attached if you want invisible walls.
    public GameObject wallPrefab;
    public GameObject UpperwallPrefab;// A generic prefab for all walls
    public PhysicsMaterial2D wallPhysicsMaterial; // Assign the "Bouncy" physics material here

    void Start()
    {
        CreateBoundaryWalls();
    }

    void CreateBoundaryWalls()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("Main Camera not found! Ensure your camera is tagged 'MainCamera'.");
            return;
        }

        // Calculate screen edge coordinates in world space
        // The Z-depth is important for Camera.ViewportToWorldPoint in 2D to place objects correctly
        float cameraZ = mainCamera.transform.position.z;
        Vector2 screenBottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, -cameraZ));
        Vector2 screenTopRight = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, -cameraZ));

        float wallThickness = 0.5f; // Arbitrary thickness for the walls

        // Top Wall
        GameObject topWall = Instantiate(UpperwallPrefab, transform);
        topWall.transform.position = new Vector2(0, screenTopRight.y + wallThickness / 2);
        topWall.transform.localScale = new Vector2(Mathf.Abs(screenTopRight.x - screenBottomLeft.x) + wallThickness, wallThickness);
        SetupWallCollider(topWall, "Wall");

        // Bottom Wall (Game Over Zone)
        GameObject bottomWall = Instantiate(wallPrefab, transform);
        bottomWall.transform.position = new Vector2(0, screenBottomLeft.y - wallThickness / 2);
        bottomWall.transform.localScale = new Vector2(Mathf.Abs(screenTopRight.x - screenBottomLeft.x) + wallThickness, wallThickness);
        SetupWallCollider(bottomWall, "GameOver", isTrigger: true); // Make bottom wall a trigger for game over

        // Left Wall
        GameObject leftWall = Instantiate(wallPrefab, transform);
        leftWall.transform.position = new Vector2(screenBottomLeft.x - wallThickness / 2, 0);
        leftWall.transform.localScale = new Vector2(wallThickness, Mathf.Abs(screenTopRight.y - screenBottomLeft.y) + wallThickness);
        SetupWallCollider(leftWall, "Wall");

        // Right Wall
        GameObject rightWall = Instantiate(wallPrefab, transform);
        rightWall.transform.position = new Vector2(screenTopRight.x + wallThickness / 2, 0);
        rightWall.transform.localScale = new Vector2(wallThickness, Mathf.Abs(screenTopRight.y - screenBottomLeft.y) + wallThickness);
        SetupWallCollider(rightWall, "Wall");
    }

    void SetupWallCollider(GameObject wall, string tagName, bool isTrigger = false)
    {
        wall.tag = tagName; // Assign a tag for identification (e.g., "Wall", "GameOver")
        Rigidbody2D rb = wall.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static; // Walls should not move, so set as Static Rigidbody

        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.isTrigger = isTrigger; // Set as trigger if it's the game over zone
        collider.sharedMaterial = wallPhysicsMaterial; // Assign the bouncy material for consistent bounces
    }
}