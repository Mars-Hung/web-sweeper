using System;
using UnityEngine;

namespace Silkspan.Data
{
    public enum ShiftMood
    {
        QuietAftermath = 0,
        FreshSkirmish = 1,
        BattleScene = 2
    }

    /// <summary>
    /// One walkable block in a side-view skyline. X is the left edge, in meters.
    /// </summary>
    [Serializable]
    public class BuildingSpec
    {
        public float x;
        public float width = 6f;
        public float height = 8f;
        public int floors = 4;

        [Range(-0.15f, 0.15f)]
        public float tintShift;
    }

    /// <summary>
    /// Authored level. Web strands are not stored here — <see cref="Web.WebRecipeGenerator"/>
    /// builds them from <see cref="battleIntensity"/> and <see cref="seed"/> so a district
    /// can grow to dozens of shifts without hand-placing silk.
    /// </summary>
    [CreateAssetMenu(fileName = "DistrictLevel", menuName = "Silkspan/District Level")]
    public class DistrictLevel : ScriptableObject
    {
        public string levelId = "level";
        public string displayName = "Untitled Rooftop";
        public string districtName = "Ling Harbor";

        [TextArea(2, 5)]
        public string briefing = "";

        [Range(0f, 1f)]
        public float battleIntensity = 0.2f;

        public int seed = 1;
        public float timeLimitSeconds = 90f;

        [Range(1f, 100f)]
        public float cleanTargetPercent = 80f;

        public Color skyTop = new Color(0.45f, 0.68f, 0.82f, 1f);
        public Color skyBottom = new Color(0.96f, 0.86f, 0.7f, 1f);
        public Color buildingTint = new Color(0.45f, 0.4f, 0.42f, 1f);
        public Color canalTint = new Color(0.18f, 0.42f, 0.48f, 1f);
        public BuildingSpec[] buildings = Array.Empty<BuildingSpec>();

        public ShiftMood Mood
        {
            get
            {
                if (battleIntensity < 0.3f)
                {
                    return ShiftMood.QuietAftermath;
                }

                if (battleIntensity < 0.7f)
                {
                    return ShiftMood.FreshSkirmish;
                }

                return ShiftMood.BattleScene;
            }
        }

        public string MoodLabel => Mood switch
        {
            ShiftMood.QuietAftermath => "Quiet aftermath",
            ShiftMood.FreshSkirmish => "Fresh skirmish",
            ShiftMood.BattleScene => "Battle scene"
        };
    }
}
