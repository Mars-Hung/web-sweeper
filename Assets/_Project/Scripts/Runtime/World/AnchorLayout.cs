using System.Collections.Generic;
using Silkspan.Data;
using UnityEngine;

namespace Silkspan.World
{
    public enum AnchorRole
    {
        RoofLeft = 0,
        RoofRight = 1,
        Mast = 2,
        FloorLeft = 3,
        FloorRight = 4
    }

    /// <summary>
    /// Shared facade points. The web generator and the grapple rings both read this
    /// so a cable always meets a real corner of a building.
    /// </summary>
    public static class AnchorLayout
    {
        public readonly struct FacadeAnchor
        {
            public readonly Vector2 Point;
            public readonly int BuildingIndex;
            public readonly AnchorRole Role;
            public readonly int Floor;

            public FacadeAnchor(Vector2 point, int buildingIndex, AnchorRole role, int floor)
            {
                Point = point;
                BuildingIndex = buildingIndex;
                Role = role;
                Floor = floor;
            }
        }

        public static List<FacadeAnchor> Collect(IReadOnlyList<BuildingSpec> buildings)
        {
            var anchors = new List<FacadeAnchor>();
            if (buildings == null)
            {
                return anchors;
            }

            for (int i = 0; i < buildings.Count; i++)
            {
                BuildingSpec building = buildings[i];
                if (building == null || building.width < 1.5f || building.height < 2f)
                {
                    continue;
                }

                float left = building.x;
                float right = building.x + building.width;
                float top = building.height;
                anchors.Add(new FacadeAnchor(new Vector2(left + 0.35f, top), i, AnchorRole.RoofLeft, 0));
                anchors.Add(new FacadeAnchor(new Vector2(right - 0.35f, top), i, AnchorRole.RoofRight, 0));
                anchors.Add(new FacadeAnchor(new Vector2((left + right) * 0.5f, top + 0.85f), i, AnchorRole.Mast, 0));

                int floors = Mathf.Max(1, building.floors);
                for (int floor = 1; floor < floors; floor++)
                {
                    float y = building.height * (floor / (float)floors);
                    anchors.Add(new FacadeAnchor(new Vector2(left, y), i, AnchorRole.FloorLeft, floor));
                    anchors.Add(new FacadeAnchor(new Vector2(right, y), i, AnchorRole.FloorRight, floor));
                }
            }

            return anchors;
        }

        public static bool IsGrapplePoint(in FacadeAnchor anchor)
        {
            return anchor.Role switch
            {
                AnchorRole.RoofLeft => true,
                AnchorRole.RoofRight => true,
                AnchorRole.Mast => true,
                AnchorRole.FloorLeft => (anchor.Floor % 2) == 0,
                AnchorRole.FloorRight => (anchor.Floor % 2) == 0
            };
        }
    }
}
