using System;
using System.Collections.Generic;
using DeepDelve.Core;

namespace DeepDelve.Cards
{
    /// <summary>
    /// The three card piles of one battle: draw pile, hand and discard pile.
    /// Created fresh per battle from the run's deck, so battle-only changes never leak into the run.
    /// </summary>
    public class DeckManager
    {
        private readonly List<CardInstance> drawPile;
        private readonly List<CardInstance> hand = new List<CardInstance>();
        private readonly List<CardInstance> discardPile = new List<CardInstance>();
        private readonly Random rng;

        public IReadOnlyList<CardInstance> Hand => hand;
        public int DrawPileCount => drawPile.Count;
        public int DiscardPileCount => discardPile.Count;

        /// <summary>Raised whenever any pile changes. UI listens to refresh hand and pile counts.</summary>
        public event Action Changed;

        /// <summary>Raised when the discard pile is shuffled back into the draw pile.</summary>
        public event Action Reshuffled;

        public DeckManager(IEnumerable<CardInstance> cards, Random rng)
        {
            this.rng = rng;
            drawPile = new List<CardInstance>(cards);
            drawPile.Shuffle(rng);
        }

        /// <summary>
        /// Draws up to <paramref name="count"/> cards. An empty draw pile is refilled by shuffling the
        /// discard pile; if both are empty, drawing simply stops.
        /// </summary>
        public void Draw(int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (drawPile.Count == 0)
                {
                    if (discardPile.Count == 0)
                        break;
                    ReshuffleDiscardIntoDraw();
                }

                int top = drawPile.Count - 1; // the end of the list is the top of the pile
                hand.Add(drawPile[top]);
                drawPile.RemoveAt(top);
            }
            Changed?.Invoke();
        }

        /// <summary>Moves one card from the hand to the discard pile (after it is played).</summary>
        public void Discard(CardInstance card)
        {
            if (hand.Remove(card))
            {
                discardPile.Add(card);
                Changed?.Invoke();
            }
        }

        /// <summary>Moves the whole hand to the discard pile (end of turn).</summary>
        public void DiscardHand()
        {
            discardPile.AddRange(hand);
            hand.Clear();
            Changed?.Invoke();
        }

        private void ReshuffleDiscardIntoDraw()
        {
            drawPile.AddRange(discardPile);
            discardPile.Clear();
            drawPile.Shuffle(rng);
            Reshuffled?.Invoke();
        }
    }
}
