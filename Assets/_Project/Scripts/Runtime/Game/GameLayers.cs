namespace Silkspan.Game
{
    public static class GameLayers
    {
        public const int Building = 6;
        public const int Player = 7;
        public const int Web = 8;

        public static int BuildingMask => 1 << Building;

        public static int WebMask => 1 << Web;

        public static int GroundMask => BuildingMask | WebMask;
    }
}
