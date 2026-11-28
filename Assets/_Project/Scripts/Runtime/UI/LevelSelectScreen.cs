using Silkspan.Data;
using Silkspan.Game;
using Silkspan.Web;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Silkspan.UI
{
    public sealed class LevelSelectScreen : MonoBehaviour
    {
        void Start()
        {
            Time.timeScale = 1f;
            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.orthographic = true;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.1f, 0.14f, 0.2f, 1f);
            }

            UiFactory.EnsureEventSystem();
            Canvas canvas = UiFactory.CreateCanvas("LevelSelect");
            Text header = UiFactory.CreateText(canvas.transform, "Choose a rooftop", 48, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleCenter);
            UiFactory.Place(header.rectTransform, new Vector2(0.5f, 1f), new Vector2(800f, 70f), new Vector2(0f, -70f));
            Text sub = UiFactory.CreateText(
                canvas.transform,
                "Battle scenes leave far more silk. Quiet aftermaths are almost clean already.",
                22,
                FontStyle.Normal,
                new Color(0.85f, 0.88f, 0.9f, 1f),
                TextAnchor.MiddleCenter);
            UiFactory.Place(sub.rectTransform, new Vector2(0.5f, 1f), new Vector2(1100f, 36f), new Vector2(0f, -120f));

            LevelCatalog catalog = Resources.Load<LevelCatalog>("LevelCatalog");
            if (catalog == null || catalog.levels == null || catalog.levels.Length == 0)
            {
                Text missing = UiFactory.CreateText(canvas.transform, "Level catalog is missing from Resources.", 28, FontStyle.Bold, UiFactory.Amber, TextAnchor.MiddleCenter);
                UiFactory.Place(missing.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(800f, 80f), Vector2.zero);
            }
            else
            {
                float span = 560f;
                float start = -span * (catalog.levels.Length - 1) * 0.5f;
                for (int i = 0; i < catalog.levels.Length; i++)
                {
                    DistrictLevel level = catalog.levels[i];
                    if (level == null)
                    {
                        continue;
                    }

                    BuildCard(canvas.transform, level, new Vector2(start + (span * i), -30f));
                }
            }

            Button back = UiFactory.CreateButton(canvas.transform, "Back", () => SceneManager.LoadScene(SceneNames.Title));
            UiFactory.Place(back.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(180f, 52f), new Vector2(120f, 48f));
        }

        static void BuildCard(Transform parent, DistrictLevel level, Vector2 position)
        {
            Image card = UiFactory.CreatePanel(parent, new Color(0.08f, 0.1f, 0.14f, 0.92f));
            UiFactory.Place(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(500f, 620f), position);

            Text name = UiFactory.CreateText(card.transform, level.displayName, 32, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleCenter);
            UiFactory.Place(name.rectTransform, new Vector2(0.5f, 1f), new Vector2(460f, 50f), new Vector2(0f, -40f));

            Text district = UiFactory.CreateText(card.transform, level.districtName + "   ·   " + level.MoodLabel, 20, FontStyle.Normal, UiFactory.Amber, TextAnchor.MiddleCenter);
            UiFactory.Place(district.rectTransform, new Vector2(0.5f, 1f), new Vector2(460f, 32f), new Vector2(0f, -84f));

            Image bar = UiFactory.CreateBar(card.transform, IntensityColor(level.battleIntensity), out Image fill);
            UiFactory.Place(bar.rectTransform, new Vector2(0.5f, 1f), new Vector2(420f, 18f), new Vector2(0f, -130f));
            UiFactory.SetBar(fill, level.battleIntensity);

            WebRecipe recipe = WebRecipeGenerator.Generate(level);
            Text density = UiFactory.CreateText(
                card.transform,
                "Intensity " + Mathf.RoundToInt(level.battleIntensity * 100f) + "     Silk lines " + recipe.Strands.Count
                    + "\nQuota " + Mathf.RoundToInt(level.cleanTargetPercent) + "%     Time " + Mathf.RoundToInt(level.timeLimitSeconds) + "s",
                20,
                FontStyle.Normal,
                UiFactory.Paper,
                TextAnchor.MiddleCenter);
            UiFactory.Place(density.rectTransform, new Vector2(0.5f, 1f), new Vector2(440f, 70f), new Vector2(0f, -190f));

            Text briefing = UiFactory.CreateText(card.transform, level.briefing, 20, FontStyle.Normal, new Color(0.9f, 0.9f, 0.86f, 1f), TextAnchor.UpperLeft);
            UiFactory.Place(briefing.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(440f, 180f), new Vector2(0f, 10f));

            ProgressStore.Record record = ProgressStore.Get(level.levelId);
            string best = record.Stars > 0 ? "Best stars " + record.Stars + " / 3    Pay " + record.Score : "No shift on record";
            Text stars = UiFactory.CreateText(card.transform, best, 18, FontStyle.Italic, UiFactory.Amber, TextAnchor.MiddleCenter);
            UiFactory.Place(stars.rectTransform, new Vector2(0.5f, 0f), new Vector2(440f, 36f), new Vector2(0f, 150f));

            string id = level.levelId;
            Button play = UiFactory.CreateButton(card.transform, "Clock in", () =>
            {
                RunSelection.Select(id);
                SceneManager.LoadScene(SceneNames.Game);
            });
            UiFactory.Place(play.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(280f, 58f), new Vector2(0f, 78f));
        }

        static Color IntensityColor(float intensity)
        {
            return Color.Lerp(new Color(0.55f, 0.78f, 0.72f, 1f), new Color(0.9f, 0.42f, 0.18f, 1f), intensity);
        }
    }
}
