namespace GameCore.Core
{
    public enum GameDifficulty
    {
        Easy,
        Medium,
        Hard
    }

    public static class GameSettings
    {
        public static GameDifficulty SelectedDifficulty { get; set; } = GameDifficulty.Easy;
    }
}
