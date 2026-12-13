using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Config")]
    public LevelData[] allLevels;
    public GridManager gridManager;
    public GameHUD gameHUD;
    public WinLosePanel winLosePanel;

    int currentLevelIndex = 0;
    LevelData currentLevel;
    int currentScore = 0;
    int movesUsed = 0;
    int movesRemaining;
    bool isLevelComplete = false;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LoadLevel(SaveManager.GetCurrentLevel());
    }

    public void LoadLevel(int levelIndex)
    {
        currentLevelIndex = Mathf.Clamp(levelIndex, 0, allLevels.Length - 1);
        currentLevel = allLevels[currentLevelIndex];
        SaveManager.SetCurrentLevel(currentLevelIndex);

        currentScore = 0;
        movesUsed = 0;
        movesRemaining = currentLevel.targetMoves;
        isLevelComplete = false;

        gridManager.width = currentLevel.width;
        gridManager.height = currentLevel.height;
        gridManager.availableTypes = currentLevel.availablePieceTypes.Length > 0
            ? currentLevel.availablePieceTypes
            : new[] { PieceType.Red, PieceType.Blue, PieceType.Green, PieceType.Yellow, PieceType.Purple, PieceType.Orange };

        gameHUD.SetLevelInfo(currentLevelIndex + 1, currentLevel.objectiveType, currentLevel.targetScore);
        gameHUD.UpdateScore(0);
        gameHUD.UpdateMoves(movesRemaining);

        gridManager.OnScoreChanged += OnScoreChanged;
        gridManager.OnMoveUsed += OnMoveUsed;
        gridManager.OnBoardStable += CheckWinCondition;

        gridManager.GenerateGrid();
        StartCoroutine(gridManager.FillEmptyCellsRoutine());
    }

    void OnScoreChanged(int amount)
    {
        currentScore += amount;
        gameHUD.UpdateScore(currentScore);
        CheckWinCondition();
    }

    void OnMoveUsed()
    {
        if (isLevelComplete) return;
        movesUsed++;
        movesRemaining--;
        gameHUD.UpdateMoves(movesRemaining);
        CheckWinCondition();
    }

    void CheckWinCondition()
    {
        if (isLevelComplete) return;

        bool won = false;
        bool lost = false;

        switch (currentLevel.objectiveType)
        {
            case LevelObjectiveType.Score:
                won = currentScore >= currentLevel.targetScore;
                lost = movesRemaining <= 0 && !won;
                break;
            case LevelObjectiveType.Moves:
                won = true;
                lost = movesRemaining <= 0;
                break;
        }

        if (won) StartCoroutine(WinLevel());
        else if (lost) StartCoroutine(LoseLevel());
    }

    IEnumerator WinLevel()
    {
        isLevelComplete = true;
        gridManager.OnScoreChanged -= OnScoreChanged;
        gridManager.OnMoveUsed -= OnMoveUsed;
        gridManager.OnBoardStable -= CheckWinCondition;

        int stars = CalculateStars();
        SaveManager.SaveLevelResult(currentLevelIndex, stars, currentScore);

        yield return new WaitForSeconds(0.5f);
        winLosePanel.ShowWin(stars, currentScore, currentLevelIndex < allLevels.Length - 1);
    }

    IEnumerator LoseLevel()
    {
        isLevelComplete = true;
        gridManager.OnScoreChanged -= OnScoreChanged;
        gridManager.OnMoveUsed -= OnMoveUsed;
        gridManager.OnBoardStable -= CheckWinCondition;

        yield return new WaitForSeconds(0.5f);
        winLosePanel.ShowLose();
    }

    int CalculateStars()
    {
        for (int i = currentLevel.starThresholds.Length - 1; i >= 0; i--)
            if (currentScore >= currentLevel.starThresholds[i]) return i + 1;
        return 0;
    }

    public void ContinueLevel()
    {
        isLevelComplete = false;
        movesRemaining += 5;
        gameHUD.UpdateMoves(movesRemaining);
        gridManager.OnScoreChanged += OnScoreChanged;
        gridManager.OnMoveUsed += OnMoveUsed;
        gridManager.OnBoardStable += CheckWinCondition;
    }

    public void OnRetry() => LoadLevel(currentLevelIndex);
    public void OnNextLevel() => LoadLevel(currentLevelIndex + 1);
    public void OnMainMenu() => SceneManager.LoadScene("MainMenu");
}