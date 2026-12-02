namespace DeepDelve.Battle
{
    /// <summary>The phases of a battle. Only <see cref="PlayerTurn"/> accepts player input.</summary>
    public enum BattleState
    {
        NotStarted,
        PlayerTurnStart,
        PlayerTurn,
        EnemyTurn,
        Victory,
        Defeat
    }
}
