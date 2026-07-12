using System.Collections.Generic;
using AlgoRun.Core;
using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.UI
{
    /// <summary>
    /// Settings panel shared by the main menu and the pause menu. Controls music /
    /// sound volume, fullscreen and screen resolution, and persists changes.
    /// Resolution is chosen with prev/next buttons to avoid a bespoke dropdown.
    /// </summary>
    public sealed class SettingsMenu : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider soundSlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Text resolutionLabel;
        [SerializeField] private Button resPrevButton;
        [SerializeField] private Button resNextButton;
        [SerializeField] private Button closeButton;

        private readonly List<Vector2Int> _resolutions = new List<Vector2Int>();
        private int _resIndex;

        private void Awake()
        {
            if (panel != null) panel.SetActive(false);
            BuildResolutionList();

            if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusicChanged);
            if (soundSlider != null) soundSlider.onValueChanged.AddListener(OnSoundChanged);
            if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            if (resPrevButton != null) resPrevButton.onClick.AddListener(() => CycleResolution(-1));
            if (resNextButton != null) resNextButton.onClick.AddListener(() => CycleResolution(1));
            if (closeButton != null) closeButton.onClick.AddListener(Close);
        }

        public void Open()
        {
            RefreshFromSettings();
            if (panel != null) panel.SetActive(true);
        }

        public void Close()
        {
            if (AudioManager.Exists) AudioManager.Instance.PlaySfx(Sfx.ButtonClick);
            if (SettingsManager.Exists) SettingsManager.Instance.PersistSettings();
            if (panel != null) panel.SetActive(false);
        }

        /// <summary>Sync the controls with the currently saved settings.</summary>
        private void RefreshFromSettings()
        {
            if (!SettingsManager.Exists) return;
            SettingsManager s = SettingsManager.Instance;

            if (musicSlider != null) musicSlider.SetValueWithoutNotify(s.MusicVolume);
            if (soundSlider != null) soundSlider.SetValueWithoutNotify(s.SoundVolume);
            if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(s.Fullscreen);
            UpdateResolutionLabel();
        }

        private void OnMusicChanged(float v)
        {
            if (SettingsManager.Exists) SettingsManager.Instance.SetMusicVolume(v);
        }

        private void OnSoundChanged(float v)
        {
            if (SettingsManager.Exists) SettingsManager.Instance.SetSoundVolume(v);
        }

        private void OnFullscreenChanged(bool on)
        {
            if (SettingsManager.Exists) SettingsManager.Instance.SetFullscreen(on);
        }

        private void CycleResolution(int dir)
        {
            if (_resolutions.Count == 0) return;
            _resIndex = (_resIndex + dir + _resolutions.Count) % _resolutions.Count;
            Vector2Int r = _resolutions[_resIndex];
            if (SettingsManager.Exists) SettingsManager.Instance.SetResolution(r.x, r.y);
            UpdateResolutionLabel();
            if (AudioManager.Exists) AudioManager.Instance.PlaySfx(Sfx.ButtonClick);
        }

        private void UpdateResolutionLabel()
        {
            if (resolutionLabel != null && _resolutions.Count > 0)
            {
                Vector2Int r = _resolutions[_resIndex];
                resolutionLabel.text = $"{r.x} x {r.y}";
            }
        }

        private void BuildResolutionList()
        {
            _resolutions.Clear();
            foreach (Resolution res in Screen.resolutions)
            {
                var v = new Vector2Int(res.width, res.height);
                if (!_resolutions.Contains(v))
                {
                    _resolutions.Add(v);
                }
            }

            // Fallback presets if the platform reports nothing useful.
            if (_resolutions.Count == 0)
            {
                _resolutions.Add(new Vector2Int(1280, 720));
                _resolutions.Add(new Vector2Int(1920, 1080));
            }

            // Start on the entry matching the current screen size.
            _resIndex = 0;
            for (int i = 0; i < _resolutions.Count; i++)
            {
                if (_resolutions[i].x == Screen.width && _resolutions[i].y == Screen.height)
                {
                    _resIndex = i;
                    break;
                }
            }
        }
    }
}
