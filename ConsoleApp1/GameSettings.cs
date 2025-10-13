public static class GameSettings
{
    public static int MaxLevel { get; } = 100;

    public static bool IsLevelValid(int level)
    {
        return level <= MaxLevel;
    }
}