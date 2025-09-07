// LevelData.cs
using UnityEngine;
using UnityEngine.SceneManagement; // Required for scenePath

[CreateAssetMenu]
public class LevelData : ScriptableObject
{
    public string levelName = "New Level";

    public string scenePath;
    public Sprite thumbnail;
    public bool isUnlocked = false;
    public int bestScore = 0;
    // Assuming 0 to 3 stars
    public int starsAchieved = 0;
}