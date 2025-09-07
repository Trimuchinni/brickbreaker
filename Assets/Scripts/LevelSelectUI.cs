// LevelSelectUI.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq; // Required for.ToList() if you sort levels

public class LevelSelectUI : MonoBehaviour
{

    public LevelManager levelManager;
    public GameObject levelButtonPrefab;
    public RectTransform contentParent; // Assign the 'Content' GameObject's RectTransform here


    private Color lockedLevelColor = Color.gray;
    private Sprite filledStarSprite;
    private Sprite emptyStarSprite;

    void Start()
    {
        GenerateLevelButtons();
    }

    private void GenerateLevelButtons()
    {
        // Clear existing buttons if any (useful for refreshing the UI or in editor testing)
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // Optional: Sort levels if desired (e.g., by name or a custom order field)
        // levelManager.allLevels = levelManager.allLevels.OrderBy(level => level.levelName).ToList();

        foreach (LevelData level in levelManager.allLevels)
        {
            // Instantiate the button prefab as a child of the contentParent
            GameObject buttonGO = Instantiate(levelButtonPrefab, contentParent);
            Button levelButton = buttonGO.GetComponent<Button>();

            // Get references to child UI elements within the instantiated button.
            // Adjust these 'Find' calls based on your 'LevelButtonPrefab's hierarchy.
            Text levelNameText = buttonGO.GetComponentInChildren<Text>();
            Image thumbnailImage = buttonGO.transform.Find("ThumbnailImage")?.GetComponent<Image>(); // Using null-conditional operator for safety

            // Collect star images from the 'Stars' container
            List<Image> starImages = new List<Image>();
            Transform starsContainer = buttonGO.transform.Find("Stars");
            if (starsContainer != null)
            {
                for (int i = 0; i < starsContainer.childCount; i++)
                {
                    Image star = starsContainer.GetChild(i).GetComponent<Image>();
                    if (star != null)
                    {
                        starImages.Add(star);
                    }
                }
            }

            // Populate button with level-specific data
            if (levelNameText != null) levelNameText.text = level.levelName;
            if (thumbnailImage != null) thumbnailImage.sprite = level.thumbnail;

            // Set interactability and visual feedback for locked levels
            // For a real game, you'd load 'isUnlocked' from a persistent save system (e.g., GameProgressManager)
            bool isLevelActuallyUnlocked = level.isUnlocked; // For this example, we use the ScriptableObject's flag
            // In a full game, you might check: GameProgressManager.GetMaxUnlockedLevelIndex() >= level.levelIndex;

            levelButton.interactable = isLevelActuallyUnlocked;
            if (!isLevelActuallyUnlocked)
            {
                if (thumbnailImage != null) thumbnailImage.color = lockedLevelColor;
                // Optional: You could also instantiate a lock icon prefab here or enable a child lock image
            }
            else
            {
                if (thumbnailImage != null) thumbnailImage.color = Color.white; // Ensure it's not gray if unlocked
            }

            // Display stars based on achieved progress
            for (int i = 0; i < starImages.Count; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].sprite = (i < level.starsAchieved) ? filledStarSprite : emptyStarSprite;
                    starImages[i].gameObject.SetActive(true); // Ensure star images are visible
                }
            }

            // Add click listener to load the respective scene
            string sceneToLoadPath = level.scenePath;
            levelButton.onClick.AddListener(() => LoadLevel(sceneToLoadPath)); // [11, 12, 13]
        }

        // Important: Force layout rebuild after adding dynamic content to ensure UI updates correctly
        LayoutRebuilder.MarkLayoutForRebuild(contentParent); // [7, 6]
    }

    private void LoadLevel(string scenePath)
    {
        if (string.IsNullOrEmpty(scenePath))
        {
            Debug.LogError("Scene path is empty! Cannot load level.");
            return;
        }

        Debug.Log($"Loading level: {scenePath}");
        // Use LoadSceneAsync for smoother transitions, especially for larger scenes,
        // as it loads in the background without freezing the game.
        SceneManager.LoadSceneAsync(scenePath); // [5]
    }
}