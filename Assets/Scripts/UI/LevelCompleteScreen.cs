using AlgoRun.Core;
using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.UI
{
    /// <summary>
    /// Shown after the player walks through the exit door. Displays the star rating,
    /// move count and buttons to replay, advance, or return to the menu.
    /// </summary>
    public sealed class LevelCompleteScreen : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Text titleText;
        [SerializeField] private Text movesText;
        [SerializeField] private StarDisplay starDisplay;
        [SerializeField] private Button replayButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Button menuButton;

        private void Awake()
        {
            if (panel != null) panel.SetActive(false);

            if (replayButton != null) replayButton.onClick.AddListener(OnReplay);
            if (nextButton != null) nextButton.onClick.AddListener(OnNext);
            if (menuButton != null) menuButton.onClick.AddListener(OnMenu);
        }

        public void Show(int stars, int moves, int optimal, int mistakes, bool isLastLevel)
        {
            if (panel != null) panel.SetActive(true);
            Time.timeScale = 0f;

            if (titleText != null)
            {
                titleText.text = isLastLevel ? "Game Complete!" : "Level Complete!";
            }
            if (movesText != null)
            {
                movesText.text = mistakes > 0
                    ? $"Moves: {moves}   (optimal {optimal})   Mistakes: {mistakes}"
                    : $"Moves: {moves}   (optimal {optimal})   No mistakes!";
            }
            if (starDisplay != null)
            {
                starDisplay.SetStars(stars);
            }
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(!isLastLevel);
            }
        }

        private void OnReplay()
        {
            Click();
            Time.timeScale = 1f;
            if (GameManager.Exists) GameManager.Instance.RestartCurrentLevel();
        }

        private void OnNext()
        {
            Click();
            Time.timeScale = 1f;
            if (GameManager.Exists) GameManager.Instance.LoadNextLevel();
        }

        private void OnMenu()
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
