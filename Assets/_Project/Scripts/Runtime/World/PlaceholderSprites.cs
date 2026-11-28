using Silkspan.Web;
using UnityEngine;
using UnityEngine.Rendering;

namespace Silkspan.World
{
    /// <summary>
    /// Readable stand-in art. Buildings, the sweeper, and junk are drawn in code
    /// so the prototype does not depend on imported sprite sheets.
    /// </summary>
    public static class PlaceholderSprites
    {
        public const float PixelsPerUnit = 16f;

        static RuntimeArt _owner;
        static Material _lineMaterial;
        static Sprite _player;
        static Sprite _hook;
        static Sprite _mote;
        static Sprite _lift;

        public static void Bind(RuntimeArt owner)
        {
            _owner = owner;
            _lineMaterial = null;
            _player = null;
            _hook = null;
            _mote = null;
            _lift = null;
        }

        public static Material LineMaterial()
        {
            if (_lineMaterial != null)
            {
                return _lineMaterial;
            }

            if (GraphicsSettings.currentRenderPipeline != null)
            {
                Shader urp = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (urp == null)
                {
                    urp = Shader.Find("Universal Render Pipeline/Unlit");
                }

                if (urp != null)
                {
                    _lineMaterial = new Material(urp);
                    _lineMaterial.color = Color.white;
                    _owner?.Own(_lineMaterial);
                    return _lineMaterial;
                }
            }

            Material source = Resources.Load<Material>("SpriteLine");
            if (source != null)
            {
                _lineMaterial = new Material(source);
                _lineMaterial.color = Color.white;
                _owner?.Own(_lineMaterial);
                return _lineMaterial;
            }

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            }

            if (shader == null)
            {
                shader = Shader.Find("Universal Render Pipeline/Unlit");
            }

            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
            }

            if (shader == null)
            {
                shader = Shader.Find("Hidden/InternalErrorShader");
            }

            _lineMaterial = new Material(shader);
            _lineMaterial.color = Color.white;
            _owner?.Own(_lineMaterial);
            return _lineMaterial;
        }

        public static void ApplyToSprites()
        {
            Material material = LineMaterial();
            SpriteRenderer[] renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].sharedMaterial = material;
            }
        }

        public static Sprite Player()
        {
            if (_player != null)
            {
                return _player;
            }

            var canvas = new PixelCanvas(24, 40);
            Color32 amber = new Color32(227, 148, 58, 255);
            Color32 amberDark = new Color32(166, 96, 32, 255);
            Color32 teal = new Color32(31, 138, 132, 255);
            Color32 ink = new Color32(27, 36, 48, 255);
            Color32 visor = new Color32(236, 244, 232, 255);
            Color32 hose = new Color32(70, 78, 86, 255);
            canvas.FillRect(7, 0, 4, 5, ink);
            canvas.FillRect(14, 0, 4, 5, ink);
            canvas.FillRect(6, 5, 5, 8, amberDark);
            canvas.FillRect(13, 5, 5, 8, amberDark);
            canvas.FillRect(5, 13, 14, 14, amber);
            canvas.FillRect(5, 20, 14, 3, teal);
            canvas.FillRect(8, 16, 4, 4, teal);
            canvas.FillRect(6, 27, 12, 10, teal);
            canvas.FillRect(7, 30, 10, 3, visor);
            canvas.FillRect(17, 14, 5, 10, hose);
            canvas.FillRect(18, 16, 3, 2, amberDark);
            canvas.FillRect(18, 20, 3, 2, amberDark);
            _player = canvas.ToSprite(new Vector2(0.5f, 0f), 26f);
            return _player;
        }

        public static Sprite Building(float width, float height, int floors, float tintShift, int seed, Color tint, float activity)
        {
            int pxW = Mathf.Max(16, Mathf.RoundToInt(width * PixelsPerUnit));
            int pxH = Mathf.Max(24, Mathf.RoundToInt(height * PixelsPerUnit));
            var canvas = new PixelCanvas(pxW, pxH);
            Color body = ShiftColor(tint, tintShift);
            canvas.Clear(body);
            canvas.FillRect(0, pxH - 5, pxW, 5, Darken(body, 0.72f));
            canvas.FillRect(0, 0, pxW, 3, Darken(body, 0.62f));
            int floorCount = Mathf.Max(1, floors);
            var rng = new System.Random(seed);
            for (int floor = 0; floor < floorCount; floor++)
            {
                int y = 5 + Mathf.RoundToInt((pxH - 16) * ((floor + 0.15f) / floorCount));
                canvas.FillRect(0, y, pxW, 2, Darken(body, 0.8f));
                int columns = Mathf.Max(1, (pxW - 6) / 12);
                int step = (pxW - 8) / columns;
                for (int column = 0; column < columns; column++)
                {
                    int x = 4 + (column * step);
                    bool lit = rng.NextDouble() < (0.22 + (activity * 0.62));
                    Color glass = lit
                        ? new Color(1f, 0.8f, 0.42f, 1f)
                        : new Color(0.12f, 0.16f, 0.22f, 1f);
                    if (activity > 0.75f && rng.NextDouble() < 0.18)
                    {
                        glass = new Color(0.86f, 0.22f, 0.18f, 1f);
                    }

                    canvas.FillRect(x, y + 4, 5, 7, glass);
                }
            }

            canvas.FillRect((pxW / 2) - 3, 3, 6, 10, Darken(body, 0.5f));
            if (pxW > 20)
            {
                canvas.FillRect(pxW / 2, pxH - 1, 2, Mathf.Min(8, pxH / 6), Darken(body, 0.4f));
            }

            return canvas.ToSprite(new Vector2(0f, 0f), PixelsPerUnit);
        }

        public static Sprite Hook()
        {
            if (_hook != null)
            {
                return _hook;
            }

            var canvas = new PixelCanvas(12, 12);
            Color32 ring = new Color32(120, 230, 214, 255);
            Color32 hot = new Color32(255, 236, 180, 255);
            for (int y = 0; y < 12; y++)
            {
                for (int x = 0; x < 12; x++)
                {
                    float dx = x - 5.5f;
                    float dy = y - 5.5f;
                    float d = Mathf.Sqrt((dx * dx) + (dy * dy));
                    if (d > 3.2f && d < 5.2f)
                    {
                        canvas.Set(x, y, ring);
                    }
                    else if (d <= 1.4f)
                    {
                        canvas.Set(x, y, hot);
                    }
                }
            }

            _hook = canvas.ToSprite(new Vector2(0.5f, 0.5f), 16f);
            return _hook;
        }

        public static Sprite Mote()
        {
            if (_mote != null)
            {
                return _mote;
            }

            var canvas = new PixelCanvas(4, 4);
            canvas.Clear(new Color(1f, 0.95f, 0.85f, 0.85f));
            _mote = canvas.ToSprite(new Vector2(0.5f, 0.5f), 16f);
            return _mote;
        }

        public static Sprite Lift()
        {
            if (_lift != null)
            {
                return _lift;
            }

            var canvas = new PixelCanvas(20, 28);
            Color32 pole = new Color32(210, 196, 160, 255);
            Color32 lamp = new Color32(64, 210, 170, 255);
            canvas.FillRect(8, 0, 4, 22, pole);
            canvas.FillRect(2, 20, 16, 6, lamp);
            canvas.FillRect(0, 0, 20, 3, new Color32(40, 120, 110, 255));
            _lift = canvas.ToSprite(new Vector2(0.5f, 0f), 16f);
            return _lift;
        }

        public static Sprite Icon(TrappedKind trapped, DebrisKind debris)
        {
            if (trapped != TrappedKind.None)
            {
                return trapped switch
                {
                    TrappedKind.None => null,
                    TrappedKind.Laundry => BoxIcon(new Color32(236, 232, 220, 255), new Color32(180, 80, 90, 255)),
                    TrappedKind.CourierDrone => BoxIcon(new Color32(90, 200, 210, 255), new Color32(240, 240, 240, 255)),
                    TrappedKind.Lantern => BoxIcon(new Color32(240, 170, 60, 255), new Color32(255, 230, 160, 255)),
                    TrappedKind.SupplyCrate => BoxIcon(new Color32(150, 96, 54, 255), new Color32(80, 50, 30, 255))
                };
            }

            return debris switch
            {
                DebrisKind.None => null,
                DebrisKind.Crate => BoxIcon(new Color32(140, 92, 52, 255), new Color32(70, 44, 24, 255)),
                DebrisKind.Cloth => BoxIcon(new Color32(220, 210, 190, 255), new Color32(160, 70, 80, 255)),
                DebrisKind.Wheel => BoxIcon(new Color32(60, 64, 70, 255), new Color32(180, 180, 180, 255))
            };
        }

        public static Sprite VerticalGradient(Color top, Color bottom)
        {
            var canvas = new PixelCanvas(4, 64);
            for (int y = 0; y < 64; y++)
            {
                Color color = Color.Lerp(bottom, top, y / 63f);
                canvas.FillRect(0, y, 4, 1, color);
            }

            return canvas.ToSprite(new Vector2(0.5f, 0.5f), 1f);
        }

        static Sprite BoxIcon(Color32 body, Color32 mark)
        {
            var canvas = new PixelCanvas(14, 14);
            canvas.FillRect(1, 1, 12, 12, body);
            canvas.FillRect(3, 6, 8, 2, mark);
            canvas.FillRect(6, 3, 2, 8, mark);
            return canvas.ToSprite(new Vector2(0.5f, 0.5f), 16f);
        }

        static Color ShiftColor(Color tint, float shift)
        {
            Color.RGBToHSV(tint, out float h, out float s, out float v);
            h = Mathf.Repeat(h + shift, 1f);
            return Color.HSVToRGB(h, s, v);
        }

        static Color Darken(Color color, float scale)
        {
            return new Color(color.r * scale, color.g * scale, color.b * scale, 1f);
        }

        sealed class PixelCanvas
        {
            readonly Color32[] _pixels;
            readonly int _width;
            readonly int _height;

            public PixelCanvas(int width, int height)
            {
                _width = width;
                _height = height;
                _pixels = new Color32[width * height];
            }

            public void Clear(Color color)
            {
                var packed = (Color32)color;
                for (int i = 0; i < _pixels.Length; i++)
                {
                    _pixels[i] = packed;
                }
            }

            public void Set(int x, int y, Color32 color)
            {
                if ((uint)x >= (uint)_width || (uint)y >= (uint)_height)
                {
                    return;
                }

                _pixels[(y * _width) + x] = color;
            }

            public void FillRect(int x, int y, int width, int height, Color color)
            {
                FillRect(x, y, width, height, (Color32)color);
            }

            public void FillRect(int x, int y, int width, int height, Color32 color)
            {
                for (int yy = y; yy < y + height; yy++)
                {
                    for (int xx = x; xx < x + width; xx++)
                    {
                        Set(xx, yy, color);
                    }
                }
            }

            public Sprite ToSprite(Vector2 pivot, float pixelsPerUnit)
            {
                var texture = new Texture2D(_width, _height, TextureFormat.RGBA32, false);
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
                texture.SetPixels32(_pixels);
                texture.Apply(false, false);
                var sprite = Sprite.Create(texture, new Rect(0f, 0f, _width, _height), pivot, pixelsPerUnit);
                _owner?.Own(texture);
                _owner?.Own(sprite);
                return sprite;
            }
        }
    }
}
