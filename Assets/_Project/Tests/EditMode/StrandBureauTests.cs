using System.Collections.Generic;
using NUnit.Framework;
using Silkspan.Data;
using Silkspan.Game;
using Silkspan.Web;
using UnityEngine;

namespace Silkspan.Tests
{
    public class StrandBureauTests
    {
        [Test]
        public void IntensityAloneMultipliesSilk()
        {
            List<BuildingSpec> buildings = SampleSkyline();
            WebRecipe quiet = WebRecipeGenerator.Generate(buildings, 0.15f, 42);
            WebRecipe battle = WebRecipeGenerator.Generate(buildings, 0.95f, 42);

            Assert.That(battle.Strands.Count, Is.GreaterThan(quiet.Strands.Count * 3));
            Assert.That(battle.TotalMass, Is.GreaterThan(quiet.TotalMass * 4f));
            Assert.That(quiet.BlockingCount, Is.EqualTo(0));
            Assert.That(battle.BlockingCount, Is.GreaterThan(0));
            Assert.That(quiet.TrappedCount, Is.EqualTo(0));
            Assert.That(battle.TrappedCount, Is.GreaterThan(0));
            Assert.That(quiet.Strands.Count, Is.LessThan(40));
            Assert.That(battle.Strands.Count, Is.LessThan(450));
        }

        [Test]
        public void SameSeedIsDeterministic()
        {
            List<BuildingSpec> buildings = SampleSkyline();
            WebRecipe first = WebRecipeGenerator.Generate(buildings, 0.72f, 99);
            WebRecipe second = WebRecipeGenerator.Generate(buildings, 0.72f, 99);
            Assert.That(second.Strands.Count, Is.EqualTo(first.Strands.Count));
            Assert.That(second.TotalMass, Is.EqualTo(first.TotalMass).Within(0.001f));
            Assert.That(second.Strands[0].A, Is.EqualTo(first.Strands[0].A));
            Assert.That(second.Strands[0].Thickness, Is.EqualTo(first.Strands[0].Thickness).Within(0.0001f));
        }

        [Test]
        public void StarsFollowQuotaTimeAndRescue()
        {
            Assert.That(StarRating.Evaluate(false, 100f, 1f, true), Is.EqualTo(0));
            Assert.That(StarRating.Evaluate(true, 70f, 0.05f, false), Is.EqualTo(1));
            Assert.That(StarRating.Evaluate(true, 92f, 0.05f, false), Is.EqualTo(2));
            Assert.That(StarRating.Evaluate(true, 70f, 0.3f, false), Is.EqualTo(2));
            Assert.That(StarRating.Evaluate(true, 100f, 0.2f, true), Is.EqualTo(3));
            Assert.That(StarRating.Evaluate(true, 100f, 0.2f, false), Is.EqualTo(2));
            Assert.That(StarRating.Evaluate(true, 100f, 0.1f, true), Is.EqualTo(2));
        }

        [Test]
        public void CatalogShiftsGetDenser()
        {
            LevelCatalog catalog = Resources.Load<LevelCatalog>("LevelCatalog");
            Assert.That(catalog, Is.Not.Null, "Resources/LevelCatalog is missing.");
            Assert.That(catalog.levels, Is.Not.Null);
            Assert.That(catalog.levels.Length, Is.EqualTo(3));
            Assert.That(catalog.levels[0].battleIntensity, Is.LessThan(catalog.levels[1].battleIntensity));
            Assert.That(catalog.levels[1].battleIntensity, Is.LessThan(catalog.levels[2].battleIntensity));

            WebRecipe quiet = WebRecipeGenerator.Generate(catalog.levels[0]);
            WebRecipe battle = WebRecipeGenerator.Generate(catalog.levels[2]);
            Assert.That(battle.Strands.Count, Is.GreaterThan(quiet.Strands.Count * 3));
            Assert.That(battle.TotalMass, Is.GreaterThan(quiet.TotalMass * 4f));
            Assert.That(quiet.BlockingCount, Is.EqualTo(0));
            Assert.That(battle.BlockingCount, Is.GreaterThan(0));
        }

        static List<BuildingSpec> SampleSkyline()
        {
            return new List<BuildingSpec>
            {
                Block(0f, 6f, 10f, 5),
                Block(9f, 5f, 14f, 7),
                Block(16f, 6f, 9f, 4),
                Block(25f, 5f, 16f, 8),
                Block(33f, 7f, 12f, 6),
                Block(43f, 6f, 15f, 7)
            };
        }

        static BuildingSpec Block(float x, float width, float height, int floors)
        {
            return new BuildingSpec
            {
                x = x,
                width = width,
                height = height,
                floors = floors
            };
        }
    }
}
