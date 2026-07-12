using UnityEngine;
using UnityEngine.UI;

namespace AlgoRun.UI
{
    /// <summary>
    /// Shows an earned star rating as a row of filled / empty star icons.
    /// Reusable on the level-complete screen and (optionally) the level select.
    /// </summary>
    public sealed class StarDisplay : MonoBehaviour
    {
        [SerializeField] private Image[] starImages = new Image[3];
        [SerializeField] private Sprite filledSprite;
        [SerializeField] private Sprite emptySprite;

        /// <summary>Light up <paramref name="stars"/> of the star icons.</summary>
        public void SetStars(int stars)
        {
            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] == null)
                {
                    continue;
                }
                starImages[i].sprite = i < stars ? filledSprite : emptySprite;
                starImages[i].color = i < stars ? Color.white : new Color(1f, 1f, 1f, 0.4f);
            }
        }
    }
}
