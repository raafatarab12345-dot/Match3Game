using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject levelSelectPanel;
    public GameObject settingsPanel;

    [Header("Main Menu")]
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;
    public TextMeshProUGUI totalStarsText;

    [Header("Level Select")]
    public Transform levelButtonContainer;
    public GameObject levelButtonPrefab;
    public Button backFromLevelsButton;

    [Header("Settings")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle vibrationToggle;
    public Button backFromSettingsButton;

    void Awake()
    {
        playButton.onClick.AddListener(() => ShowPanel(levelSelectPanel));
        settingsButton.onClick.AddListener(() => ShowPanel(settingsPanel));
        quitButton.onClick.AddListener(Application.Quit);
        backFromLevelsButton.onClick.AddListener(() => ShowPanel(mainPanel));
        backFromSettingsButton.onClick.AddListener(() => ShowPanel(mainPanel));

        musicSlider.onValueChanged.AddListener(v => SaveSettings());
        sfxSlider.onValueChanged.AddListener(v => SaveSettings());
        vibrationToggle.onValueChanged.AddListener(v => SaveSettings());
    }

    void Start()
    {
        LoadSettings();
        RefreshLevelSelect();
        UpdateTotalStars();
    }

    void ShowPanel(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        levelSelectPanel.SetActive(panel == levelSelectPanel);
        settingsPanel.SetActive(panel == settingsPanel);
    }

    void RefreshLevelSelect()
    {
        foreach (Transform child in levelButtonContainer) Destroy(child.gameObject);

        var levels = Resources.LoadAll<LevelData>("Levels");
        for (int i = 0; i < levels.Length; i++)
        {
            bool unlocked = SaveManager.IsLevelUnlocked(i);
            int stars = SaveManager.GetLevelStars(i);

            GameObject btn = Instantiate(levelButtonPrefab, levelButtonContainer);
            btn.transform.Find("Text").GetComponent<TextMeshProUGUI>().text = $"{i + 1}";
            btn.transform.Find("Stars").GetComponent<StarDisplay>().SetStars(stars);
            btn.GetComponent<Button>().interactable = unlocked;
            if (unlocked)
            {
                int idx = i;
                btn.GetComponent<Button>().onClick.AddListener(() => StartLevel(idx));
            }
        }
    }

    void StartLevel(int index)
    {
        SaveManager.SetCurrentLevel(index);
        SceneManager.LoadScene("GameScene");
    }

    void UpdateTotalStars() => totalStarsText.text = $"⭐ {SaveManager.GetTotalStars()}";

    void LoadSettings()
    {
        var s = SaveManager.GetSettings();
        musicSlider.value = s.musicVolume;
        sfxSlider.value = s.sfxVolume;
        vibrationToggle.isOn = s.vibration;
        AudioListener.volume = s.musicVolume;
    }

    void SaveSettings()
    {
        var s = new SaveManager.SettingsData
        {
            musicVolume = musicSlider.value,
            sfxVolume = sfxSlider.value,
            vibration = vibrationToggle.isOn
        };
        SaveManager.SaveSettings(s);
    }
}