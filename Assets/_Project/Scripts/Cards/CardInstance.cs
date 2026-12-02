namespace DeepDelve.Cards
{
    /// <summary>
    /// One physical copy of a card in the run's deck. Five Pickaxe Swings are five instances
    /// sharing one <see cref="CardData"/>, so each copy can be tracked (and later upgraded)
    /// without touching the shared asset.
    /// </summary>
    public class CardInstance
    {
        public CardData Data { get; }
        public int Cost => Data.Cost;

        public CardInstance(CardData data)
        {
            Data = data;
        }

        public string GetDescription(EffectContext ctx) => Data.GetDescription(ctx);

        public override string ToString() => Data.DisplayName;
    }
}
