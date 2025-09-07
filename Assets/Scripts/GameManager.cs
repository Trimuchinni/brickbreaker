using UnityEngine;
using TMPro; // Required for TextMeshProUGUI
using UnityEngine.SceneManagement; // Required for scene management
using UnityEngine.UI; // Required for Button

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // Singleton instance for global access


    public TextMeshProUGUI scoreText; // Assign your UI TextMeshPro element here
    private int currentScore = 0;


    private int totalBricksInLevel; // Tracks how many bricks are in the current level
    private int destroyedBricksCount = 0; // Counts destroyed bricks in the current level
    public GameObject levelCompletePanel; // UI Panel to show when level is complete
    public TextMeshProUGUI finalScoreText; // Text to display final score on level complete panel
    public Button nextLevelButton; // Button to load the next level

    public GameObject gameOverPanel; // UI Panel to show when game is over
    public TextMeshProUGUI gameOverScoreText; // Text to display final score on game over panel
    public Button restartButton; // Button to restart the game

    public GameObject BrickPrefab;

    // Awake is called when the script instance is being loaded
    void Awake()
    {
        Debug.Log("-----------------");
        Debug.Log(DataHolder.prefabsToLoad);
        // Implement Singleton pattern: ensure only one GameManager exists
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Destroy duplicate GameManagers
        }
        else
        {
            Instance = this;
            // Keep GameManager alive across scene loads
            DontDestroyOnLoad(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        UpdateScoreDisplay(); // Initialize score display to 0
        InitializeLevel(); // Setup initial level state
    }

    // Called when a new scene is loaded (e.g., next level)
    //void OnEnable()
    //{
    //    SceneManager.sceneLoaded += OnSceneLoaded;
    //}

    //void OnDisable()
    //{
    //    SceneManager.sceneLoaded -= OnSceneLoaded;
    //}

    //void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    //{
    //    // Re-initialize level data when a new scene loads
    //    InitializeLevel();
    //}

    void InitializeLevel()
    {
        destroyedBricksCount = 0;
        // Find all active bricks in the current scene.
        // Ensure bricks have the 'Brick' script attached.
        totalBricksInLevel = DataHolder.prefabsToLoad;
        Debug.Log($"Level initialized with {totalBricksInLevel} bricks.");

        // Hide the level complete panel at the start of a new level
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }
        // Hide the game over panel at the start of a new level
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        // Reset ball and paddle positions for new level
        // (This logic would be in Ball.cs and PaddleController.cs, called from here)

        initializeBricks();
    }
    void initializeBricks()
    {
        float brickDiameter = BrickPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        // Get leftmost world position at desired Y
        Debug.Log("Brick"+brickDiameter);
        Vector3 hah = Camera.main.ScreenToWorldPoint(new Vector3((brickDiameter * 0.5f), Screen.height * 0.5f, 0));

        Vector3 leftEdge = Camera.main.ScreenToWorldPoint(new Vector3((brickDiameter*2f), Screen.height * 0.5f, 0));
        //leftEdge.y = y;
        leftEdge.z = 0f;

        for (int col = 0; col <= 3; col++)
        {
            Debug.Log("hah" + hah);
            Debug.Log("left" + leftEdge);
            Vector3 spawnPos = leftEdge + new Vector3(col * (brickDiameter + 0.5f), 0, 0)+new Vector3(brickDiameter/2f,0,0);
            Instantiate(BrickPrefab, spawnPos, Quaternion.identity);
        }
    }
    public void AddScore(int amount)
    {
        currentScore += amount;
        UpdateScoreDisplay();
    }

    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore.ToString();
        }
    }

    public void BrickDestroyed()
    {
        destroyedBricksCount++;
        if (destroyedBricksCount >= totalBricksInLevel)
        {
            LevelCompleted();
        }
    }

    void LevelCompleted()
    {
        Debug.Log("Level Completed!");
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true); // Show the level complete panel
            if (finalScoreText != null)
            {
                finalScoreText.text = "Final Score: " + currentScore.ToString(); // Display final score
            }
            if (nextLevelButton != null)
            {
                nextLevelButton.onClick.RemoveAllListeners(); // Clear previous listeners to prevent duplicates
                nextLevelButton.onClick.AddListener(LoadNextLevel); // Assign load next level function
            }
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over!");
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Show the game over panel
            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = "Final Score: " + currentScore.ToString(); // Display final score
            }
            if (restartButton != null)
            {
                restartButton.onClick.RemoveAllListeners(); // Clear previous listeners
                restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex)); // Reload current scene
            }
        }
        // Optionally, stop the ball and paddle movement here
        // FindObjectOfType<Ball>()?.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        // FindObjectOfType<PaddleController>()?.enabled = false;
    }

    public void LoadNextLevel()
    {
        // Logic for loading the next level will be detailed in Section 6
        Debug.Log("Loading next level...");
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1); // Load the next scene in Build Settings
        // Reset game state for the new level (e.g., ball position, paddle position)
        // This should ideally be handled by a ResetGame() method or similar
    }

    // Method to reset game state, useful for restarting levels or starting new ones
    public void ResetGame()
    {
        currentScore = 0;
        UpdateScoreDisplay();
        destroyedBricksCount = 0; // Reset brick count for new level
        // Additional reset logic for ball, paddle, etc.
        // (e.g., find and reset ball/paddle to start positions)
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false); // Hide panel if resetting from game over
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false); // Hide game over panel if resetting
        }
    }
}