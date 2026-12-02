using System;
using DeepDelve.Cards;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeepDelve.UI
{
    /// <summary>
    /// Draws one card. Knows nothing about battles: the owner decides what a click means
    /// (play it in the hand, pick it on the reward screen).
    /// </summary>
    [RequireComponent(typeof(Button), typeof(CanvasGroup))]
    public class CardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text costText;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.4f;

        private Button button;
        private CanvasGroup canvasGroup;

        public event Action Clicked;

        private void Awake()
        {
            button = GetComponent<Button>();
            canvasGroup = GetComponent<CanvasGroup>();
            button.onClick.AddListener(() => Clicked?.Invoke());
        }

        /// <param name="ctx">Battle context for live numbers, or null to show base numbers.</param>
        /// <param name="interactable">False dims the card and blocks clicks (e.g. not enough energy).</param>
        public void Show(CardData card, EffectContext ctx, bool interactable)
        {
            costText.text = card.Cost.ToString();
            nameText.text = card.DisplayName;
            descriptionText.text = card.GetDescription(ctx);

            button.interactable = interactable;
            canvasGroup.alpha = interactable ? 1f : disabledAlpha;
        }
    }
}
