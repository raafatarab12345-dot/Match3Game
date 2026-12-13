using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI movesText;
    public TextMeshProUGUI objectiveText;
    public Image[] starImages;
    public Sprite starFull, starEmpty;
    public Button pauseButton;
    public GameObject pausePanel;

    LevelObjectiveType currentObjective;
    int targetScore;

    void Awake()
    {
        pauseButton.onClick.AddListener(OnPause);
    }

    public void SetLevelInfo(int levelNum, LevelObjectiveType objective, int target)
    {
        levelText.text = $"المستوى {levelNum}";
        currentObjective = objective;
        targetScore = target;
        UpdateObjectiveText();
    }

    public void UpdateScore(int score)
    {
        scoreText.text = $"النقاط: {score:N0}";
    }

    public void UpdateMoves(int moves)
    {
        movesText.text = $"الحركات: {moves}";
    }

    void UpdateObjectiveText()
    {
        objectiveText.text = currentObjective switch
        {
            LevelObjectiveType.Score => $"الهدف: {targetScore:N0} نقطة",
            LevelObjectiveType.Moves => "أنهِ المستوى",
            _ => ""
        };
    }

    void OnPause()
    {
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void OnResume()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void OnMainMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}