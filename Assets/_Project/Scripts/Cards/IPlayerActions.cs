namespace DeepDelve.Cards
{
    /// <summary>
    /// Battle actions only the player has (a deck and energy). The battle implements this;
    /// effects call it without knowing about the deck or the battle class.
    /// </summary>
    public interface IPlayerActions
    {
        void DrawCards(int count);
        void GainEnergy(int amount);
    }
}
