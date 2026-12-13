using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WinLosePanel : MonoBehaviour
{
    [Header("Win Panel")]
    public GameObject winPanel;
    public TextMeshProUGUI winScoreText;
    public Image[] winStars;
    public Sprite starFull, starEmpty;
    public Button nextLevelButton;
    public Button retryButton;
    public Button menuButton;

    [Header("Lose Panel")]
    public GameObject losePanel;
    public Button loseRetryButton;
    public Button loseMenuButton;

    [Header("Rewarded Continue")]
    public Button continueWithAdButton;
    public RewardedOptionsPanel rewardedPanel;

    void Awake()
    {
        nextLevelButton.onClick.AddListener(() => LevelManager.Instance.OnNextLevel());
        retryButton.onClick.AddListener(() => LevelManager.Instance.OnRetry());
        menuButton.onClick.AddListener(() => LevelManager.Instance.OnMainMenu());
        loseRetryButton.onClick.AddListener(() => LevelManager.Instance.OnRetry());
        loseMenuButton.onClick.AddListener(() => LevelManager.Instance.OnMainMenu());
        continueWithAdButton.onClick.AddListener(OnContinueWithAd);
    }

    public void ShowWin(int stars, int score, bool hasNextLevel)
    {
        winPanel.SetActive(true);
        losePanel.SetActive(false);
        winScoreText.text = $"{score:N0}";

        for (int i = 0; i < winStars.Length; i++)
            winStars[i].sprite = i < stars ? starFull : starEmpty;

        nextLevelButton.interactable = hasNextLevel;
        Time.timeScale = 0f;
    }

    public void ShowLose()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(true);
        Time.timeScale = 0f;

        continueWithAdButton.gameObject.SetActive(AdMobManager.Instance != null &&
            AdMobManager.Instance.rewardedAd != null &&
            AdMobManager.Instance.rewardedAd.CanShowAd());
    }

    void OnContinueWithAd()
    {
        rewardedPanel.ShowForContinue(() =>
        {
            Time.timeScale = 1f;
            losePanel.SetActive(false);
            LevelManager.Instance.ContinueLevel();
        });
    }
}