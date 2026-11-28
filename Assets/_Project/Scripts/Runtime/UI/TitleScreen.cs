using Silkspan.Data;
using Silkspan.Game;
using Silkspan.Web;
using Silkspan.World;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Silkspan.UI
{
    /// <summary>
    /// Opens on a quiet piece of Ling Harbor so the silk is visible before the first shift.
    /// </summary>
    public sealed class TitleScreen : MonoBehaviour
    {
        void Start()
        {
            Time.timeScale = 1f;
            var art = gameObject.AddComponent<RuntimeArt>();
            PlaceholderSprites.Bind(art);
            BuildSkyline();
            BuildUi();
        }

        void BuildSkyline()
        {
            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.orthographic = true;
                camera.orthographicSize = 6.2f;
                camera.transform.position = new Vector3(8f, 4.2f, -10f);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.93f, 0.72f, 0.48f, 1f);
            }

            BuildingSpec[] buildings =
            {
                Block(0f, 6f, 5.5f, 3),
                Block(8.5f, 5f, 8f, 4),
                Block(16f, 7f, 6f, 3),
                Block(25.5f, 5.5f, 9f, 5)
            };
            for (int i = 0; i < buildings.Length; i++)
            {
                BuildingSpec spec = buildings[i];
                var block = new GameObject("TitleBlock");
                var renderer = block.AddComponent<SpriteRenderer>();
                renderer.sprite = PlaceholderSprites.Building(spec.width, spec.height, spec.floors, spec.tintShift, 3 + i, new Color(0.42f, 0.38f, 0.4f), 0.2f);
                renderer.sortingOrder = 0;
                block.transform.position = new Vector3(spec.x, 0f, 0f);
            }

            WebRecipe recipe = WebRecipeGenerator.Generate(buildings, 0.42f, 19);
            var points = new Vector3[9];
            for (int i = 0; i < recipe.Strands.Count; i++)
            {
                WebStrandSpec strand = recipe.Strands[i];
                var host = new GameObject("TitleSilk");
                var line = host.AddComponent<LineRenderer>();
                line.material = PlaceholderSprites.LineMaterial();
                line.positionCount = points.Length;
                line.useWorldSpace = true;
                line.widthMultiplier = strand.Thickness;
                line.startColor = strand.Color;
                line.endColor = strand.Color;
                line.numCapVertices = 3;
                line.sortingOrder = 5;
                WebStrand.FillSag(strand.A, strand.B, strand.Sag, points);
                line.SetPositions(points);
            }

            PlaceholderSprites.ApplyToSprites();
        }

        void BuildUi()
        {
            UiFactory.EnsureEventSystem();
            Canvas canvas = UiFactory.CreateCanvas("Title");
            Image panel = UiFactory.CreatePanel(canvas.transform, new Color(0.06f, 0.08f, 0.12f, 0.78f));
            UiFactory.Place(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(760f, 640f), new Vector2(0f, 10f));

            Text brand = UiFactory.CreateText(panel.transform, "STRAND BUREAU", 64, FontStyle.Bold, UiFactory.Paper, TextAnchor.MiddleCenter);
            UiFactory.Place(brand.rectTransform, new Vector2(0.5f, 1f), new Vector2(700f, 80f), new Vector2(0f, -70f));

            RawImage mark = CreateMark(panel.transform);
            if (mark != null)
            {
                UiFactory.Place(mark.rectTransform, new Vector2(0.5f, 1f), new Vector2(520f, 72f), new Vector2(0f, -150f));
            }

            Text pitch = UiFactory.CreateText(
                panel.transform,
                "Municipal webworks of Ling Harbor.\nYou are not the vigilante. You are the cleaner who comes after.",
                24,
                FontStyle.Normal,
                UiFactory.Paper,
                TextAnchor.MiddleCenter);
            UiFactory.Place(pitch.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(640f, 100f), new Vector2(0f, 40f));

            Text who = UiFactory.CreateText(
                panel.transform,
                "Qiu Luo  ·  sweeper 07  ·  amber suit, teal helmet, span hook",
                20,
                FontStyle.Italic,
                UiFactory.Amber,
                TextAnchor.MiddleCenter);
            UiFactory.Place(who.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(640f, 40f), new Vector2(0f, -30f));

            Button start = UiFactory.CreateButton(panel.transform, "Start shift", () => SceneManager.LoadScene(SceneNames.LevelSelect));
            UiFactory.Place(start.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(320f, 64f), new Vector2(0f, 170f));
            Button quit = UiFactory.CreateButton(panel.transform, "Quit", Application.Quit);
            UiFactory.Place(quit.GetComponent<RectTransform>(), new Vector2(0.5f, 0f), new Vector2(320f, 64f), new Vector2(0f, 90f));
        }

        static RawImage CreateMark(Transform parent)
        {
            Texture2D texture = Resources.Load<Texture2D>("Branding/bureau_name");
            if (texture == null)
            {
                Text fallback = UiFactory.CreateText(parent, "SILKSPAN SANITATION", 22, FontStyle.Bold, UiFactory.Amber, TextAnchor.MiddleCenter);
                UiFactory.Place(fallback.rectTransform, new Vector2(0.5f, 1f), new Vector2(520f, 40f), new Vector2(0f, -148f));
                return null;
            }

            var host = new GameObject("BureauName");
            host.transform.SetParent(parent, false);
            var image = host.AddComponent<RawImage>();
            image.texture = texture;
            image.color = Color.white;
            return image;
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
