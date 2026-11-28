namespace Silkspan.Game
{
    /// <summary>
    /// 1 star meets the quota. 2 stars is a clean or a fast shift.
    /// 3 stars clears essentially everything, frees every trapped object, and keeps time in reserve.
    /// </summary>
    public static class StarRating
    {
        public const float ThoroughCleanPercent = 99f;
        public const float StrongCleanPercent = 90f;
        public const float ThoroughTimeRatio = 0.15f;
        public const float StrongTimeRatio = 0.25f;

        public static int Evaluate(bool quotaMet, float cleanPercent, float timeRemainingRatio, bool allTrappedFreed)
        {
            if (!quotaMet)
            {
                return 0;
            }

            if (cleanPercent >= ThoroughCleanPercent && allTrappedFreed && timeRemainingRatio >= ThoroughTimeRatio)
            {
                return 3;
            }

            if (cleanPercent >= StrongCleanPercent || timeRemainingRatio >= StrongTimeRatio)
            {
                return 2;
            }

            return 1;
        }
    }
}
