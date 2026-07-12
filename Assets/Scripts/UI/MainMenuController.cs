using AlgoRun.Core;
using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.UI
{
    /// <summary>
    /// Drives the main menu scene: Play (level select), Instructions, Credits,
    /// Settings and Quit. Locked levels are shown but not clickable.
    /// </summary>
    public sealed class MainMenuController : MonoBehaviour
    {
        [Header("Root buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button instructionsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Panels")]
        [SerializeField] private GameObject levelSelectPanel;
        [SerializeField] private GameObject instructionsPanel;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private SettingsMenu settingsMenu;

        [Header("Level select")]
        [SerializeField] private Button[] levelButtons = new Button[3];
        [SerializeField] private GameObject[] lockIcons = new GameObject[3];

        private void Start()
        {
            HideAllPanels();

            if (playButton != null) playButton.onClick.AddListener(() => { Click(); TogglePanel(levelSelectPanel); });
            if (instructionsButton != null) instructionsButton.onClick.AddListener(() => { Click(); TogglePanel(instructionsPanel); });
            if (creditsButton != null) creditsButton.onClick.AddListener(() => { Click(); TogglePanel(creditsPanel); });
            if (settingsButton != null && settingsMenu != null) settingsButton.onClick.AddListener(() => { Click(); settingsMenu.Open(); });
            if (quitButton != null) quitButton.onClick.AddListener(OnQuit);

            SetupLevelButtons();
        }

        private void SetupLevelButtons()
        {
            GameData data = GameManager.Exists ? GameManager.Instance.Data : GameData.CreateDefault();

            for (int i = 0; i < levelButtons.Length; i++)
            {
                int levelNumber = i + 1;
                bool unlocked = data.GetLevel(levelNumber).Unlocked;

                if (levelButtons[i] != null)
                {
                    levelButtons[i].interactable = unlocked;
                    levelButtons[i].onClick.AddListener(() => OnSelectLevel(levelNumber));
                }
                if (i < lockIcons.Length && lockIcons[i] != null)
                {
                    lockIcons[i].SetActive(!unlocked);
                }
            }
        }

        private void OnSelectLevel(int levelNumber)
        {
            Click();
            if (GameManager.Exists)
            {
                GameManager.Instance.LoadLevel(levelNumber);
            }
        }

        private void OnQuit()
        {
            Click();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void TogglePanel(GameObject panel)
        {
            if (panel == null) return;
            bool show = !panel.activeSelf;
            HideAllPanels();
            panel.SetActive(show);
        }

        private void HideAllPanels()
        {
            if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
            if (instructionsPanel != null) instructionsPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
        }

        private static void Click()
        {
            if (AudioManager.Exists) AudioManager.Instance.PlaySfx(Sfx.ButtonClick);
        }
    }
}
