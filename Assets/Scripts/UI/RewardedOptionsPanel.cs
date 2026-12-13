using UnityEngine;
using UnityEngine.UI;

public class RewardedOptionsPanel : MonoBehaviour
{
    [Header("References")]
    public GameObject panel;
    public Button extraMovesButton;
    public Button continueButton;
    public Button hintButton;
    public Button closeButton;

    [Header("Costs")]
    public int extraMovesCost = 1;
    public int continueCost = 1;
    public int hintCost = 1;

    System.Action<RewardType> onRewardClaimed;

    public enum RewardType { ExtraMoves, Continue, Hint }

    void Awake()
    {
        extraMovesButton.onClick.AddListener(() => RequestReward(RewardType.ExtraMoves));
        continueButton.onClick.AddListener(() => RequestReward(RewardType.Continue));
        hintButton.onClick.AddListener(() => RequestReward(RewardType.Hint));
        closeButton.onClick.AddListener(Hide);
    }

    public void ShowForExtraMoves(System.Action onSuccess)
    {
        onRewardClaimed = (type) => { if (type == RewardType.ExtraMoves) onSuccess?.Invoke(); };
        panel.SetActive(true);
        continueButton.gameObject.SetActive(false);
        hintButton.gameObject.SetActive(false);
    }

    public void ShowForContinue(System.Action onSuccess)
    {
        onRewardClaimed = (type) => { if (type == RewardType.Continue) onSuccess?.Invoke(); };
        panel.SetActive(true);
        extraMovesButton.gameObject.SetActive(false);
        hintButton.gameObject.SetActive(false);
    }

    public void ShowForHint(System.Action onSuccess)
    {
        onRewardClaimed = (type) => { if (type == RewardType.Hint) onSuccess?.Invoke(); };
        panel.SetActive(true);
        extraMovesButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
    }

    RewardType currentRewardType;

    void RequestReward(RewardType type)
    {
        currentRewardType = type;
        AdMobManager.Instance.OnRewardedSuccess += OnRewardedSuccess;
        AdMobManager.Instance.OnRewardedFailed += OnRewardedFailed;
        AdMobManager.Instance.ShowRewarded(type.ToString());
    }

    void OnRewardedSuccess()
    {
        Cleanup();
        onRewardClaimed?.Invoke(currentRewardType);
        Hide();
    }

    void OnRewardedFailed()
    {
        Cleanup();
    }

    void Cleanup()
    {
        AdMobManager.Instance.OnRewardedSuccess -= OnRewardedSuccess;
        AdMobManager.Instance.OnRewardedFailed -= OnRewardedFailed;
    }

    void Hide() => panel.SetActive(false);
}