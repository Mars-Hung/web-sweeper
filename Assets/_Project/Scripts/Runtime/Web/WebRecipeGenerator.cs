using System.Collections.Generic;
using Silkspan.Data;
using Silkspan.World;
using UnityEngine;

namespace Silkspan.Web
{
    /// <summary>
    /// Builds the silk a fight leaves behind. Intensity is the only density knob:
    /// a quiet aftermath is a handful of thin roofline cables, a battle scene is a
    /// curtain of thick gap-crossing lines, sticky patches, debris, and trapped objects.
    /// Same seed always returns the same recipe.
    /// </summary>
    public static class WebRecipeGenerator
    {
        const float DiagonalBudget = 7f;
        const float CobwebBudget = 4f;
        const float WildBudget = 36f;

        public static WebRecipe Generate(DistrictLevel level)
        {
            if (level == null)
            {
                throw new System.ArgumentNullException(nameof(level));
            }

            BuildingSpec[] buildings = level.buildings ?? System.Array.Empty<BuildingSpec>();
            return Generate(buildings, level.battleIntensity, level.seed);
        }

        public static WebRecipe Generate(IReadOnlyList<BuildingSpec> buildings, float intensity, int seed)
        {
            intensity = Mathf.Clamp01(intensity);
            var rng = new System.Random(seed);
            var recipe = new WebRecipe();
            var seen = new HashSet<long>();
            List<AnchorLayout.FacadeAnchor> anchors = AnchorLayout.Collect(buildings);

            for (int i = 0; i < buildings.Count - 1; i++)
            {
                if (buildings[i] == null || buildings[i + 1] == null)
                {
                    continue;
                }

                AddGapCables(recipe, seen, anchors, buildings, i, i + 1, intensity, rng);
            }

            if (intensity >= 0.35f)
            {
                for (int i = 0; i < buildings.Count - 2; i++)
                {
                    if (rng.NextDouble() > intensity)
                    {
                        continue;
                    }

                    TryAddRoles(
                        recipe,
                        seen,
                        anchors,
                        buildings,
                        i,
                        AnchorRole.RoofRight,
                        i + 2,
                        AnchorRole.RoofLeft,
                        intensity,
                        rng,
                        true);
                }
            }

            int wild = Mathf.RoundToInt(Mathf.Lerp(0f, WildBudget, intensity * intensity));
            for (int n = 0; n < wild; n++)
            {
                TryAddWild(recipe, seen, anchors, buildings, intensity, rng);
            }

            int cobwebs = Mathf.RoundToInt(Mathf.Lerp(0f, CobwebBudget, intensity));
            for (int building = 0; building < buildings.Count; building++)
            {
                for (int n = 0; n < cobwebs; n++)
                {
                    TryAddCobweb(recipe, seen, anchors, buildings, building, intensity, rng);
                }
            }

            ApplyAftermath(recipe, intensity, rng);
            return recipe;
        }

        static void AddGapCables(
            WebRecipe recipe,
            HashSet<long> seen,
            List<AnchorLayout.FacadeAnchor> anchors,
            IReadOnlyList<BuildingSpec> buildings,
            int left,
            int right,
            float intensity,
            System.Random rng)
        {
            TryAddRoles(recipe, seen, anchors, buildings, left, AnchorRole.RoofRight, right, AnchorRole.RoofLeft, intensity, rng, true);

            int diagonals = Mathf.RoundToInt(Mathf.Lerp(0f, DiagonalBudget, intensity));
            for (int n = 0; n < diagonals; n++)
            {
                AnchorLayout.FacadeAnchor a = RandomOnBuilding(anchors, left, rng);
                AnchorLayout.FacadeAnchor b = RandomOnBuilding(anchors, right, rng);
                TryAdd(recipe, seen, buildings, a, b, intensity, rng, true);
            }

            int sharedFloors = SharedFloors(buildings[left], buildings[right]);
            int floorTies = Mathf.RoundToInt(Mathf.Lerp(0f, sharedFloors, intensity));
            for (int floor = 1; floor <= floorTies; floor++)
            {
                TryAddFloor(recipe, seen, anchors, buildings, left, right, floor, intensity, rng);
            }
        }

        static void ApplyAftermath(WebRecipe recipe, float intensity, System.Random rng)
        {
            int blockingBudget = intensity < 0.4f
                ? 0
                : Mathf.RoundToInt(Mathf.Lerp(2f, 9f, (intensity - 0.4f) / 0.6f));
            int trappedCap = intensity < 0.3f
                ? 0
                : Mathf.RoundToInt(Mathf.Lerp(1f, 6f, intensity));
            int debrisCap = Mathf.RoundToInt(Mathf.Lerp(0f, 16f, intensity));

            var order = new List<WebStrandSpec>(recipe.Strands);
            order.Sort((a, b) => b.Length.CompareTo(a.Length));

            for (int i = 0; i < order.Count; i++)
            {
                WebStrandSpec strand = order[i];
                if (blockingBudget <= 0)
                {
                    break;
                }

                if (!strand.CrossesGap || !IsMostlyHorizontal(strand))
                {
                    continue;
                }

                if (strand.Thickness < 0.12f)
                {
                    continue;
                }

                strand.Blocking = true;
                strand.Sticky = true;
                blockingBudget--;
                recipe.BlockingCount++;
            }

            for (int i = 0; i < order.Count; i++)
            {
                WebStrandSpec strand = order[i];
                if (strand.Trapped != TrappedKind.None || strand.Length < 2.5f)
                {
                    continue;
                }

                if (recipe.TrappedCount >= trappedCap)
                {
                    break;
                }

                if (rng.NextDouble() > 0.45f + (intensity * 0.4f))
                {
                    continue;
                }

                strand.Trapped = PickTrapped(rng);
                strand.Debris = DebrisKind.None;
                recipe.TrappedCount++;
            }

            for (int i = 0; i < recipe.Strands.Count; i++)
            {
                WebStrandSpec strand = recipe.Strands[i];
                if (strand.Trapped != TrappedKind.None || recipe.DebrisCount >= debrisCap)
                {
                    continue;
                }

                if (rng.NextDouble() > 0.15f + (intensity * 0.55f))
                {
                    continue;
                }

                strand.Debris = PickDebris(rng);
                recipe.DebrisCount++;
            }
        }

        static void TryAddWild(
            WebRecipe recipe,
            HashSet<long> seen,
            List<AnchorLayout.FacadeAnchor> anchors,
            IReadOnlyList<BuildingSpec> buildings,
            float intensity,
            System.Random rng)
        {
            if (anchors.Count < 2)
            {
                return;
            }

            var a = anchors[rng.Next(anchors.Count)];
            var b = anchors[rng.Next(anchors.Count)];
            if (a.BuildingIndex == b.BuildingIndex)
            {
                return;
            }

            float distance = Vector2.Distance(a.Point, b.Point);
            float maxSpan = Mathf.Lerp(8f, 18f, intensity);
            if (distance < 3f || distance > maxSpan)
            {
                return;
            }

            TryAdd(recipe, seen, buildings, a, b, intensity, rng, true);
        }

        static void TryAddCobweb(
            WebRecipe recipe,
            HashSet<long> seen,
            List<AnchorLayout.FacadeAnchor> anchors,
            IReadOnlyList<BuildingSpec> buildings,
            int building,
            float intensity,
            System.Random rng)
        {
            AnchorLayout.FacadeAnchor a = RandomOnBuilding(anchors, building, rng);
            AnchorLayout.FacadeAnchor b = RandomOnBuilding(anchors, building, rng);
            if (a.Role == b.Role && a.Floor == b.Floor)
            {
                return;
            }

            TryAdd(recipe, seen, buildings, a, b, intensity, rng, false);
        }

        static void TryAddRoles(
            WebRecipe recipe,
            HashSet<long> seen,
            List<AnchorLayout.FacadeAnchor> anchors,
            IReadOnlyList<BuildingSpec> buildings,
            int buildingA,
            AnchorRole roleA,
            int buildingB,
            AnchorRole roleB,
            float intensity,
            System.Random rng,
            bool crossesGap)
        {
            if (!TryFind(anchors, buildingA, roleA, 0, out AnchorLayout.FacadeAnchor a))
            {
                return;
            }

            if (!TryFind(anchors, buildingB, roleB, 0, out AnchorLayout.FacadeAnchor b))
            {
                return;
            }

            TryAdd(recipe, seen, buildings, a, b, intensity, rng, crossesGap);
        }

        static void TryAddFloor(
            WebRecipe recipe,
            HashSet<long> seen,
            List<AnchorLayout.FacadeAnchor> anchors,
            IReadOnlyList<BuildingSpec> buildings,
            int left,
            int right,
            int floor,
            float intensity,
            System.Random rng)
        {
            if (!TryFind(anchors, left, AnchorRole.FloorRight, floor, out AnchorLayout.FacadeAnchor a))
            {
                return;
            }

            if (!TryFind(anchors, right, AnchorRole.FloorLeft, floor, out AnchorLayout.FacadeAnchor b))
            {
                return;
            }

            TryAdd(recipe, seen, buildings, a, b, intensity, rng, true);
        }

        static void TryAdd(
            WebRecipe recipe,
            HashSet<long> seen,
            IReadOnlyList<BuildingSpec> buildings,
            AnchorLayout.FacadeAnchor a,
            AnchorLayout.FacadeAnchor b,
            float intensity,
            System.Random rng,
            bool crossesGap)
        {
            if (a.BuildingIndex == b.BuildingIndex && a.Floor == b.Floor && a.Role == b.Role)
            {
                return;
            }

            float distance = Vector2.Distance(a.Point, b.Point);
            if (distance < 1.25f || distance > 22f)
            {
                return;
            }

            if (crossesGap && BlockedByOtherBuilding(a, b, buildings))
            {
                return;
            }

            long key = StrandKey(a.Point, b.Point);
            if (!seen.Add(key))
            {
                return;
            }

            float thickness = Mathf.Lerp(0.09f, 0.3f, intensity) * Range(rng, 0.82f, 1.28f);
            if (crossesGap && intensity > 0.65f && a.Role == AnchorRole.RoofRight)
            {
                thickness *= 1.25f;
            }

            var strand = new WebStrandSpec
            {
                A = a.Point,
                B = b.Point,
                Thickness = thickness,
                Sag = Range(rng, 0.18f, 0.55f) + (distance * 0.035f),
                Sticky = !crossesGap ? false : rng.NextDouble() < intensity * 0.8f,
                CrossesGap = crossesGap && a.BuildingIndex != b.BuildingIndex,
                Color = SilkColor(intensity, rng)
            };
            recipe.Strands.Add(strand);
        }

        static Color SilkColor(float intensity, System.Random rng)
        {
            Color clean = new Color(0.86f, 0.93f, 0.97f, 0.92f);
            Color sticky = new Color(0.95f, 0.66f, 0.22f, 0.96f);
            Color color = Color.Lerp(clean, sticky, intensity * Range(rng, 0.65f, 1f));
            if (rng.NextDouble() < intensity * 0.28f)
            {
                Color scorched = new Color(0.32f, 0.28f, 0.24f, 0.94f);
                color = Color.Lerp(color, scorched, 0.72f);
            }

            return color;
        }

        static bool BlockedByOtherBuilding(
            AnchorLayout.FacadeAnchor a,
            AnchorLayout.FacadeAnchor b,
            IReadOnlyList<BuildingSpec> buildings)
        {
            for (int sample = 1; sample <= 3; sample++)
            {
                Vector2 point = Vector2.Lerp(a.Point, b.Point, sample / 4f);
                for (int i = 0; i < buildings.Count; i++)
                {
                    if (i == a.BuildingIndex || i == b.BuildingIndex || buildings[i] == null)
                    {
                        continue;
                    }

                    if (InsideBuilding(point, buildings[i]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        static bool InsideBuilding(Vector2 point, BuildingSpec building)
        {
            return point.x > building.x + 0.45f
                && point.x < building.x + building.width - 0.45f
                && point.y > 0.4f
                && point.y < building.height - 0.35f;
        }

        static bool IsMostlyHorizontal(WebStrandSpec strand)
        {
            float dx = Mathf.Abs(strand.B.x - strand.A.x);
            float dy = Mathf.Abs(strand.B.y - strand.A.y);
            return dx > 1.5f && dy < dx * 0.55f;
        }

        static int SharedFloors(BuildingSpec a, BuildingSpec b)
        {
            if (a == null || b == null)
            {
                return 0;
            }

            return Mathf.Max(0, Mathf.Min(a.floors, b.floors) - 1);
        }

        static AnchorLayout.FacadeAnchor RandomOnBuilding(List<AnchorLayout.FacadeAnchor> anchors, int building, System.Random rng)
        {
            int count = 0;
            for (int i = 0; i < anchors.Count; i++)
            {
                if (anchors[i].BuildingIndex == building)
                {
                    count++;
                }
            }

            if (count == 0)
            {
                return default;
            }

            int pick = rng.Next(count);
            for (int i = 0; i < anchors.Count; i++)
            {
                if (anchors[i].BuildingIndex != building)
                {
                    continue;
                }

                if (pick == 0)
                {
                    return anchors[i];
                }

                pick--;
            }

            return default;
        }

        static bool TryFind(
            List<AnchorLayout.FacadeAnchor> anchors,
            int building,
            AnchorRole role,
            int floor,
            out AnchorLayout.FacadeAnchor found)
        {
            for (int i = 0; i < anchors.Count; i++)
            {
                AnchorLayout.FacadeAnchor anchor = anchors[i];
                if (anchor.BuildingIndex == building && anchor.Role == role && (role == AnchorRole.RoofLeft || role == AnchorRole.RoofRight || role == AnchorRole.Mast || anchor.Floor == floor))
                {
                    found = anchor;
                    return true;
                }
            }

            found = default;
            return false;
        }

        static TrappedKind PickTrapped(System.Random rng)
        {
            int roll = rng.Next(4);
            return roll switch
            {
                0 => TrappedKind.Laundry,
                1 => TrappedKind.CourierDrone,
                2 => TrappedKind.Lantern,
                3 => TrappedKind.SupplyCrate,
                _ => TrappedKind.Laundry
            };
        }

        static DebrisKind PickDebris(System.Random rng)
        {
            int roll = rng.Next(3);
            return roll switch
            {
                0 => DebrisKind.Crate,
                1 => DebrisKind.Cloth,
                2 => DebrisKind.Wheel,
                _ => DebrisKind.Crate
            };
        }

        static float Range(System.Random rng, float min, float max)
        {
            return min + ((float)rng.NextDouble() * (max - min));
        }

        static long StrandKey(Vector2 a, Vector2 b)
        {
            long ka = EndpointKey(a);
            long kb = EndpointKey(b);
            if (ka > kb)
            {
                long swap = ka;
                ka = kb;
                kb = swap;
            }

            return unchecked((ka * 397) ^ kb);
        }

        static long EndpointKey(Vector2 point)
        {
            int x = Mathf.RoundToInt(point.x * 2f);
            int y = Mathf.RoundToInt(point.y * 2f);
            return ((long)x << 32) ^ (uint)y;
        }
    }
}
