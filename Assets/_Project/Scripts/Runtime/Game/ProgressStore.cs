using System.Globalization;
using UnityEngine;

namespace Silkspan.Game
{
    /// <summary>
    /// Local bests only. Steam Cloud comes later; PlayerPrefs is enough for the prototype.
    /// </summary>
    public static class ProgressStore
    {
        const string PrefKey = "silkspan.progress.v1";

        public readonly struct Record
        {
            public readonly int Stars;
            public readonly int Score;

            public Record(int stars, int score)
            {
                Stars = stars;
                Score = score;
            }
        }

        public static Record Get(string levelId)
        {
            string raw = PlayerPrefs.GetString(PrefKey, "");
            if (string.IsNullOrEmpty(raw) || string.IsNullOrEmpty(levelId))
            {
                return default;
            }

            string[] entries = raw.Split(';');
            for (int i = 0; i < entries.Length; i++)
            {
                string[] parts = entries[i].Split('=');
                if (parts.Length != 2 || parts[0] != levelId)
                {
                    continue;
                }

                string[] numbers = parts[1].Split(',');
                if (numbers.Length != 2)
                {
                    return default;
                }

                int stars = Parse(numbers[0]);
                int score = Parse(numbers[1]);
                return new Record(stars, score);
            }

            return default;
        }

        public static void Submit(string levelId, int stars, int score)
        {
            if (string.IsNullOrEmpty(levelId) || stars <= 0)
            {
                return;
            }

            Record previous = Get(levelId);
            int bestStars = Mathf.Max(previous.Stars, stars);
            int bestScore = Mathf.Max(previous.Score, score);
            var builder = new System.Text.StringBuilder();
            string raw = PlayerPrefs.GetString(PrefKey, "");
            bool replaced = false;
            if (!string.IsNullOrEmpty(raw))
            {
                string[] entries = raw.Split(';');
                for (int i = 0; i < entries.Length; i++)
                {
                    string[] parts = entries[i].Split('=');
                    if (parts.Length != 2 || string.IsNullOrEmpty(parts[0]))
                    {
                        continue;
                    }

                    if (builder.Length > 0)
                    {
                        builder.Append(';');
                    }

                    if (parts[0] == levelId)
                    {
                        builder.Append(levelId).Append('=').Append(bestStars).Append(',').Append(bestScore);
                        replaced = true;
                    }
                    else
                    {
                        builder.Append(entries[i]);
                    }
                }
            }

            if (!replaced)
            {
                if (builder.Length > 0)
                {
                    builder.Append(';');
                }

                builder.Append(levelId).Append('=').Append(bestStars).Append(',').Append(bestScore);
            }

            PlayerPrefs.SetString(PrefKey, builder.ToString());
            PlayerPrefs.Save();
        }

        static int Parse(string value)
        {
            return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
        }
    }
}
