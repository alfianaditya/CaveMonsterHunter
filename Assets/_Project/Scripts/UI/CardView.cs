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

        [Header("Frame colour by card kind")]
        [SerializeField] private Color attackColor = new Color(0.80f, 0.25f, 0.25f);
        [SerializeField] private Color blockColor = new Color(0.20f, 0.45f, 0.75f);
        [SerializeField] private Color statusColor = new Color(0.50f, 0.30f, 0.75f);
        [SerializeField] private Color utilityColor = new Color(0.20f, 0.55f, 0.35f);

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

            button.image.color = GetFrameColor(card.Kind);
            button.interactable = interactable;
            canvasGroup.alpha = interactable ? 1f : disabledAlpha;
        }

        private Color GetFrameColor(EffectKind kind)
        {
            switch (kind)
            {
                case EffectKind.Attack: return attackColor;
                case EffectKind.Block: return blockColor;
                case EffectKind.Status: return statusColor;
                default: return utilityColor;
            }
        }
    }
}
