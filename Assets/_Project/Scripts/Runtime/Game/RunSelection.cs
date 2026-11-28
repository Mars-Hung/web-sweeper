namespace Silkspan.Game
{
    public static class SceneNames
    {
        public const string Title = "Title";
        public const string LevelSelect = "LevelSelect";
        public const string Game = "Game";
    }

    /// <summary>
    /// Survives a scene load. The level select screen writes it; the shift scene reads it.
    /// </summary>
    public static class RunSelection
    {
        public static string LevelId { get; private set; } = "";

        public static void Select(string levelId)
        {
            LevelId = levelId ?? "";
        }
    }
}
