// LevelManager.cs
using UnityEngine;
using System.Collections.Generic;

// Add this attribute to create a custom menu entry

[CreateAssetMenu(fileName = "GameLevelManager", menuName = "Game Data/Level Manager")]
public class LevelManager : ScriptableObject
{
    public List<LevelData> allLevels;
}