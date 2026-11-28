using UnityEngine;

namespace Silkspan.Data
{
    [CreateAssetMenu(fileName = "LevelCatalog", menuName = "Silkspan/Level Catalog")]
    public class LevelCatalog : ScriptableObject
    {
        public DistrictLevel[] levels = System.Array.Empty<DistrictLevel>();

        public DistrictLevel Find(string levelId)
        {
            if (string.IsNullOrEmpty(levelId) || levels == null)
            {
                return null;
            }

            for (int i = 0; i < levels.Length; i++)
            {
                DistrictLevel level = levels[i];
                if (level != null && level.levelId == levelId)
                {
                    return level;
                }
            }

            return null;
        }

        public int IndexOf(string levelId)
        {
            if (levels == null)
            {
                return -1;
            }

            for (int i = 0; i < levels.Length; i++)
            {
                DistrictLevel level = levels[i];
                if (level != null && level.levelId == levelId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
