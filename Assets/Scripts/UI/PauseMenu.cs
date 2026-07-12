using AlgoRun.Core;
using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.UI
{
    /// <summary>
    /// In-level pause overlay. Freezes time while open and offers Resume, Restart,
    /// Settings and Main Menu. Opened/closed by the level's Escape / P handler.
    /// </summary>
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private SettingsMenu settingsMenu;

        public bool IsOpen { get; private set; }

        private void Awake()
        {
            if (panel != null) panel.SetActive(false);

            if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
            if (restartButton != null) restartButton.onClick.AddListener(OnRestart);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenu);
            if (settingsButton != null && settingsMenu != null)
            {
                settingsButton.onClick.AddListener(() => { Click(); settingsMenu.Open(); });
            }
        }

        public void Toggle()
        {
            if (IsOpen) Resume();
            else Open();
        }

        public void Open()
        {
            Click();
            IsOpen = true;
            if (panel != null) panel.SetActive(true);
            Time.timeScale = 0f; // freeze gameplay
        }

        public void Resume()
        {
            Click();
            IsOpen = false;
            if (settingsMenu != null) settingsMenu.Close();
            if (panel != null) panel.SetActive(false);
            Time.timeScale = 1f;
        }

        private void OnRestart()
        {
            Click();
            Time.timeScale = 1f;
            if (GameManager.Exists) GameManager.Instance.RestartCurrentLevel();
        }

        private void OnMainMenu()
        {
            Click();
            Time.timeScale = 1f;
            if (GameManager.Exists) GameManager.Instance.LoadMainMenu();
        }

        private static void Click()
        {
            if (AudioManager.Exists) AudioManager.Instance.PlaySfx(Sfx.ButtonClick);
        }
    }
}
