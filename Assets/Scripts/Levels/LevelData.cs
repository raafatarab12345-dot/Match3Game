using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int levelNumber;
    public int width = 8;
    public int height = 8;
    public LevelObjectiveType objectiveType;
    public int targetScore = 1000;
    public int targetMoves = 20;
    public int[] starThresholds = { 500, 1500, 3000 };
    public PieceType[] availablePieceTypes;
    public ObstacleData[] obstacles;
}

public enum LevelObjectiveType
{
    Score,
    Moves,
    ClearJelly,
    CollectItems
}

[System.Serializable]
public class ObstacleData
{
    public int x, y;
    public ObstacleType type;
    public int health = 1;
}

public enum ObstacleType { None, Jelly, Block, Ice }