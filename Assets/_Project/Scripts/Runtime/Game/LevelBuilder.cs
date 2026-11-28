using Silkspan.Data;
using Silkspan.Player;
using Silkspan.UI;
using Silkspan.Web;
using Silkspan.World;
using UnityEngine;

namespace Silkspan.Game
{
    /// <summary>
    /// Turns a <see cref="DistrictLevel"/> into roofs, silk, and the sweeper.
    /// One gameplay scene plays every district.
    /// </summary>
    public sealed class LevelBuilder : MonoBehaviour
    {
        void Awake()
        {
            Time.timeScale = 1f;
            Physics2D.gravity = new Vector2(0f, -28f);
            var art = gameObject.AddComponent<RuntimeArt>();
            PlaceholderSprites.Bind(art);

            LevelCatalog catalog = Resources.Load<LevelCatalog>("LevelCatalog");
            DistrictLevel level = Resolve(catalog);
            if (level == null || level.buildings == null || level.buildings.Length == 0)
            {
                Debug.LogError("Strand Bureau could not load a district level. Check Resources/LevelCatalog.");
                return;
            }

            Build(level, catalog, art);
        }

        static DistrictLevel Resolve(LevelCatalog catalog)
        {
            if (catalog == null || catalog.levels == null || catalog.levels.Length == 0)
            {
                return null;
            }

            DistrictLevel selected = catalog.Find(RunSelection.LevelId);
            return selected != null ? selected : catalog.levels[0];
        }

        void Build(DistrictLevel level, LevelCatalog catalog, RuntimeArt art)
        {
            Bounds2 bounds = Measure(level);
            DressCity(level, bounds);
            SpawnBuildings(level, art);
            SpawnHooks(level);

            var webRoot = new GameObject("Webs").transform;
            WebRecipe recipe = WebRecipeGenerator.Generate(level);
            var tracker = gameObject.AddComponent<WebCleanupTracker>();
            for (int i = 0; i < recipe.Strands.Count; i++)
            {
                WebStrand strand = WebStrand.Spawn(recipe.Strands[i], webRoot);
                tracker.Register(strand);
            }

            string nextId = NextLevelId(catalog, level.levelId);
            var session = gameObject.AddComponent<GameSession>();
            session.Configure(level, tracker, recipe.TrappedCount, nextId);

            SweeperController sweeper = SpawnSweeper(level, art);
            sweeper.Session = session;
            sweeper.RememberSafePoint();
            SpawnLift(level, session);
            ConfigureCamera(level, bounds, sweeper.transform);
            SpawnMotes(level, bounds);

            var hud = gameObject.AddComponent<GameplayHud>();
            hud.Bind(session);
            PlaceholderSprites.ApplyToSprites();
        }

        static void DressCity(DistrictLevel level, Bounds2 bounds)
        {
            Sprite gradient = PlaceholderSprites.VerticalGradient(level.skyTop, level.skyBottom);
            var sky = new GameObject("Sky");
            var skyRenderer = sky.AddComponent<SpriteRenderer>();
            skyRenderer.sprite = gradient;
            skyRenderer.sortingOrder = -30;
            float width = bounds.MaxX - bounds.MinX + 30f;
            float height = Mathf.Max(30f, bounds.MaxY + 16f);
            sky.transform.position = new Vector3((bounds.MinX + bounds.MaxX) * 0.5f, (height * 0.5f) - 4f, 0f);
            sky.transform.localScale = new Vector3(width / 4f, height / 64f, 1f);

            var canal = new GameObject("Canal");
            var canalRenderer = canal.AddComponent<SpriteRenderer>();
            canalRenderer.sprite = PlaceholderSprites.VerticalGradient(level.canalTint, Color.Lerp(level.canalTint, Color.black, 0.4f));
            canalRenderer.sortingOrder = -5;
            float canalWidth = bounds.MaxX - bounds.MinX + 16f;
            canal.transform.position = new Vector3((bounds.MinX + bounds.MaxX) * 0.5f, -1.5f, 0f);
            canal.transform.localScale = new Vector3(canalWidth / 4f, 3f / 64f, 1f);

            for (int i = 0; i < level.buildings.Length; i++)
            {
                BuildingSpec spec = level.buildings[i];
                if (spec == null)
                {
                    continue;
                }

                var far = new GameObject("FarBlock");
                var renderer = far.AddComponent<SpriteRenderer>();
                renderer.sprite = PlaceholderSprites.Building(spec.width, spec.height, spec.floors, spec.tintShift, level.seed + i, level.buildingTint * 0.55f, 0f);
                renderer.sortingOrder = -12;
                renderer.color = new Color(0.55f, 0.6f, 0.7f, 1f);
                far.transform.position = new Vector3(spec.x - 1.2f, 0.4f, 0f);
                far.transform.localScale = new Vector3(1.08f, 1.12f, 1f);
            }
        }

        static void SpawnBuildings(DistrictLevel level, RuntimeArt art)
        {
            var surface = new PhysicsMaterial2D("Rooftop")
            {
                friction = 0.8f,
                bounciness = 0f
            };
            art.Own(surface);

            for (int i = 0; i < level.buildings.Length; i++)
            {
                BuildingSpec spec = level.buildings[i];
                if (spec == null)
                {
                    continue;
                }

                var block = new GameObject("Building");
                block.layer = GameLayers.Building;
                block.transform.position = new Vector3(spec.x, 0f, 0f);
                var renderer = block.AddComponent<SpriteRenderer>();
                renderer.sprite = PlaceholderSprites.Building(
                    spec.width,
                    spec.height,
                    spec.floors,
                    spec.tintShift,
                    level.seed + (i * 17),
                    level.buildingTint,
                    level.battleIntensity);
                renderer.sortingOrder = 0;
                var collider = block.AddComponent<BoxCollider2D>();
                collider.size = new Vector2(spec.width, spec.height);
                collider.offset = new Vector2(spec.width * 0.5f, spec.height * 0.5f);
                collider.sharedMaterial = surface;
            }
        }

        static void SpawnHooks(DistrictLevel level)
        {
            var anchors = AnchorLayout.Collect(level.buildings);
            for (int i = 0; i < anchors.Count; i++)
            {
                AnchorLayout.FacadeAnchor anchor = anchors[i];
                if (!AnchorLayout.IsGrapplePoint(anchor))
                {
                    continue;
                }

                var ring = new GameObject("Hook");
                ring.transform.position = anchor.Point;
                var renderer = ring.AddComponent<SpriteRenderer>();
                renderer.sprite = PlaceholderSprites.Hook();
                renderer.sortingOrder = 18;
                ring.AddComponent<HookRing>();
            }
        }

        static SweeperController SpawnSweeper(DistrictLevel level, RuntimeArt art)
        {
            BuildingSpec home = level.buildings[0];
            var host = new GameObject("Sweeper");
            host.layer = GameLayers.Player;
            host.transform.position = new Vector3(home.x + (home.width * 0.5f), home.height + 0.2f, 0f);

            var renderer = host.AddComponent<SpriteRenderer>();
            renderer.sprite = PlaceholderSprites.Player();
            renderer.sortingOrder = 40;

            var body = host.AddComponent<Rigidbody2D>();
            body.gravityScale = 1f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.linearDamping = 0f;

            var capsule = host.AddComponent<CapsuleCollider2D>();
            capsule.direction = CapsuleDirection2D.Vertical;
            capsule.size = new Vector2(0.52f, 1.38f);
            capsule.offset = new Vector2(0f, 0.7f);
            var suit = new PhysicsMaterial2D("Suit") { friction = 0.4f, bounciness = 0f };
            art.Own(suit);
            capsule.sharedMaterial = suit;

            host.AddComponent<SpanHook>();
            SweeperController sweeper = host.AddComponent<SweeperController>();
            host.AddComponent<SolventCutter>();
            return sweeper;
        }

        static void SpawnLift(DistrictLevel level, GameSession session)
        {
            BuildingSpec last = level.buildings[level.buildings.Length - 1];
            var host = new GameObject("ServiceLift");
            host.transform.position = new Vector3(last.x + (last.width * 0.5f), last.height, 0f);
            var renderer = host.AddComponent<SpriteRenderer>();
            renderer.sprite = PlaceholderSprites.Lift();
            renderer.sortingOrder = 16;
            var trigger = host.AddComponent<BoxCollider2D>();
            trigger.isTrigger = true;
            trigger.size = new Vector2(1.3f, 2.1f);
            trigger.offset = new Vector2(0f, 1.05f);
            host.AddComponent<ExitLift>().Bind(session);

            var sign = new GameObject("LiftSign");
            sign.transform.position = host.transform.position + new Vector3(0f, 2.3f, 0f);
            var mesh = sign.AddComponent<TextMesh>();
            mesh.text = "LIFT";
            mesh.characterSize = 0.08f;
            mesh.fontSize = 64;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = new Color(0.7f, 1f, 0.9f, 1f);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            mesh.font = font;
            sign.GetComponent<MeshRenderer>().sortingOrder = 17;
        }

        static void ConfigureCamera(DistrictLevel level, Bounds2 bounds, Transform target)
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                var host = new GameObject("Main Camera");
                host.tag = "MainCamera";
                camera = host.AddComponent<Camera>();
                host.AddComponent<AudioListener>();
            }

            camera.orthographic = true;
            camera.orthographicSize = 7.15f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = level.skyBottom;
            camera.transform.position = new Vector3(target.position.x, target.position.y + 1f, -10f);
            CameraRig rig = camera.GetComponent<CameraRig>();
            if (rig == null)
            {
                rig = camera.gameObject.AddComponent<CameraRig>();
            }

            rig.Target = target;
            rig.Min = new Vector2(bounds.MinX + 4f, 3.2f);
            rig.Max = new Vector2(bounds.MaxX - 2f, Mathf.Max(6f, bounds.MaxY - 2f));
        }

        static void SpawnMotes(DistrictLevel level, Bounds2 bounds)
        {
            if (level.battleIntensity < 0.55f)
            {
                return;
            }

            int count = Mathf.RoundToInt(Mathf.Lerp(8f, 28f, level.battleIntensity));
            var rng = new System.Random(level.seed + 99);
            var field = new GameObject("Motes");
            var drift = field.AddComponent<MoteDrift>();
            float width = bounds.MaxX - bounds.MinX + 8f;
            for (int i = 0; i < count; i++)
            {
                var mote = new GameObject("Mote");
                mote.transform.SetParent(field.transform, false);
                float x = bounds.MinX + ((float)rng.NextDouble() * width);
                float y = 2f + ((float)rng.NextDouble() * Mathf.Max(4f, bounds.MaxY));
                mote.transform.position = new Vector3(x, y, 0f);
                var renderer = mote.AddComponent<SpriteRenderer>();
                renderer.sprite = PlaceholderSprites.Mote();
                renderer.sortingOrder = 8;
                renderer.color = new Color(1f, 0.9f, 0.7f, 0.45f);
            }

            drift.MinX = bounds.MinX - 2f;
            drift.MaxX = bounds.MaxX + 4f;
            drift.Speed = 0.35f + (level.battleIntensity * 0.4f);
        }

        static string NextLevelId(LevelCatalog catalog, string levelId)
        {
            if (catalog == null)
            {
                return "";
            }

            int index = catalog.IndexOf(levelId);
            if (index < 0 || catalog.levels == null || index + 1 >= catalog.levels.Length)
            {
                return "";
            }

            DistrictLevel next = catalog.levels[index + 1];
            return next != null ? next.levelId : "";
        }

        static Bounds2 Measure(DistrictLevel level)
        {
            float minX = float.MaxValue;
            float maxX = float.MinValue;
            float maxY = 0f;
            for (int i = 0; i < level.buildings.Length; i++)
            {
                BuildingSpec spec = level.buildings[i];
                if (spec == null)
                {
                    continue;
                }

                minX = Mathf.Min(minX, spec.x);
                maxX = Mathf.Max(maxX, spec.x + spec.width);
                maxY = Mathf.Max(maxY, spec.height);
            }

            return new Bounds2(minX, maxX, maxY);
        }

        readonly struct Bounds2
        {
            public readonly float MinX;
            public readonly float MaxX;
            public readonly float MaxY;

            public Bounds2(float minX, float maxX, float maxY)
            {
                MinX = minX;
                MaxX = maxX;
                MaxY = maxY;
            }
        }

        sealed class MoteDrift : MonoBehaviour
        {
            public float MinX;
            public float MaxX;
            public float Speed;

            void Update()
            {
                float width = Mathf.Max(1f, MaxX - MinX);
                for (int i = 0; i < transform.childCount; i++)
                {
                    Transform mote = transform.GetChild(i);
                    Vector3 position = mote.position;
                    position.x += Speed * Time.deltaTime;
                    position.y += Mathf.Sin((Time.time * 1.4f) + i) * Time.deltaTime * 0.25f;
                    if (position.x > MaxX)
                    {
                        position.x -= width;
                    }

                    mote.position = position;
                }
            }
        }
    }
}
