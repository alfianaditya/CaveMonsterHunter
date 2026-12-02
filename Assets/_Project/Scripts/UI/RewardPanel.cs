using System.Collections.Generic;
using DeepDelve.Cards;
using DeepDelve.Run;
using UnityEngine;
using UnityEngine.UI;

namespace DeepDelve.UI
{
    /// <summary>
    /// Reward screen: pick one of the offered cards or skip. Reuses the hand's card prefab.
    /// Must be active in the scene so Awake can subscribe; it then hides itself.
    /// </summary>
    public class RewardPanel : MonoBehaviour
    {
        [SerializeField] private GameController game;
        [SerializeField] private CardView cardPrefab;
        [SerializeField] private Transform cardContainer;
        [SerializeField] private Button skipButton;

        private readonly List<CardView> views = new List<CardView>();

        private void Awake()
        {
            game.Run.RewardOffered += Show;
            skipButton.onClick.AddListener(Skip);
            gameObject.SetActive(false);
        }

        private void OnDestroy() => game.Run.RewardOffered -= Show;

        private void Show(IReadOnlyList<CardData> choices)
        {
            gameObject.SetActive(true); // before Instantiate: cards under an inactive parent never get Awake

            foreach (CardView view in views)
                Destroy(view.gameObject);
            views.Clear();

            foreach (CardData card in choices)
            {
                CardView view = Instantiate(cardPrefab, cardContainer);
                view.Show(card, null, true); // no battle context: show base numbers
                view.Clicked += () => Choose(card);
                views.Add(view);
            }
        }

        private void Choose(CardData card)
        {
            gameObject.SetActive(false);
            game.Run.ChooseReward(card);
        }

        private void Skip()
        {
            gameObject.SetActive(false);
            game.Run.SkipReward();
        }
    }
}
