using System;
using System.Collections;
using Silkspan.Game;
using Silkspan.Player;
using Silkspan.World;
using UnityEngine;

namespace Silkspan.Web
{
    /// <summary>
    /// One sagging line of silk. Thin lines are triggers the sweeper can walk through.
    /// Thick battle lines across a street are solid until the solvent cuts them.
    /// </summary>
    public sealed class WebStrand : MonoBehaviour
    {
        const int Segments = 8;

        WebStrandSpec _spec;
        LineRenderer _line;
        EdgeCollider2D _collider;
        float _hp;
        float _flash;
        bool _cleared;
        bool _highlighted;
        Transform _cargo;
        readonly Vector3[] _points = new Vector3[Segments + 1];

        public float Mass => _spec != null ? _spec.Mass : 0f;

        public bool Sticky => _spec != null && _spec.Sticky;

        public bool Blocking => _spec != null && _spec.Blocking;

        public bool HadTrapped => _spec != null && _spec.Trapped != TrappedKind.None;

        public bool HadDebris => _spec != null && _spec.Debris != DebrisKind.None;

        public bool IsCleared => _cleared;

        public Vector2 Midpoint => _spec == null ? Vector2.zero : Vector2.Lerp(_spec.A, _spec.B, 0.5f);

        public event Action<WebStrand> Cleared;

        public static WebStrand Spawn(WebStrandSpec spec, Transform parent)
        {
            var host = new GameObject("WebStrand");
            host.layer = GameLayers.Web;
            host.transform.SetParent(parent, false);
            var strand = host.AddComponent<WebStrand>();
            strand.Build(spec);
            return strand;
        }

        public void SetHighlighted(bool highlighted)
        {
            _highlighted = highlighted;
        }

        public void ApplySolvent(float amount)
        {
            if (_cleared || amount <= 0f)
            {
                return;
            }

            _flash = 1f;
            _hp -= amount;
            if (_hp <= 0f)
            {
                Dissolve();
            }
        }

        void Build(WebStrandSpec spec)
        {
            _spec = spec;
            _hp = Mathf.Max(0.45f, spec.Thickness * 7.2f);
            _line = gameObject.AddComponent<LineRenderer>();
            _line.material = PlaceholderSprites.LineMaterial();
            _line.positionCount = _points.Length;
            _line.useWorldSpace = true;
            _line.numCapVertices = 3;
            _line.numCornerVertices = 2;
            _line.alignment = LineAlignment.View;
            _line.textureMode = LineTextureMode.Stretch;
            _line.sortingOrder = 12;
            _line.widthMultiplier = spec.Thickness;
            _line.startColor = spec.Color;
            _line.endColor = spec.Color;
            WriteCurve(spec.Sag);
            _line.SetPositions(_points);

            _collider = gameObject.AddComponent<EdgeCollider2D>();
            _collider.isTrigger = !spec.Blocking;
            _collider.edgeRadius = spec.Blocking ? 0.09f : 0.16f;
            _collider.sharedMaterial = SilkSurface();
            _collider.SetPoints(ColliderPoints());

            Sprite icon = PlaceholderSprites.Icon(spec.Trapped, spec.Debris);
            if (icon == null)
            {
                return;
            }

            var cargo = new GameObject(spec.Trapped != TrappedKind.None ? "Trapped" : "Debris");
            cargo.transform.SetParent(transform, false);
            cargo.transform.position = MidpointAt(spec.Sag);
            var renderer = cargo.AddComponent<SpriteRenderer>();
            renderer.sprite = icon;
            renderer.sortingOrder = 14;
            float scale = spec.Trapped != TrappedKind.None ? 1.35f : 0.85f;
            cargo.transform.localScale = new Vector3(scale, scale, 1f);
            _cargo = cargo.transform;
        }

        void Update()
        {
            if (_cleared || _line == null)
            {
                return;
            }

            _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 4f);
            Color color = _spec.Color;
            if (_highlighted)
            {
                color = Color.Lerp(color, Color.white, 0.35f + (Mathf.Sin(Time.time * 6f) * 0.2f));
            }

            if (_flash > 0f)
            {
                color = Color.Lerp(color, Color.white, _flash);
            }

            float health = Mathf.Clamp01(_hp / Mathf.Max(0.01f, _spec.Thickness * 7.2f));
            _line.widthMultiplier = _spec.Thickness * Mathf.Lerp(0.45f, 1f, health);
            _line.startColor = color;
            _line.endColor = color;
        }

        void OnTriggerStay2D(Collider2D other)
        {
            if (_cleared || _spec == null || !_spec.Sticky || _spec.Blocking)
            {
                return;
            }

            SweeperController sweeper = other.GetComponent<SweeperController>();
            if (sweeper != null)
            {
                sweeper.ApplySlow(0.35f);
            }
        }

        void Dissolve()
        {
            if (_cleared)
            {
                return;
            }

            _cleared = true;
            _collider.enabled = false;
            ShiftAudio.Break();
            bool trapped = _spec.Trapped != TrappedKind.None;
            if (_cargo != null && trapped)
            {
                _cargo.SetParent(null, true);
                _cargo.gameObject.AddComponent<RisingCargo>();
                SpawnLabel("Freed");
            }

            Cleared?.Invoke(this);
            StartCoroutine(FadeOut());
        }

        IEnumerator FadeOut()
        {
            float extraSag = _spec.Sag;
            float duration = 0.35f;
            float elapsed = 0f;
            Color color = _line.startColor;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                extraSag = _spec.Sag + (t * 1.4f);
                WriteCurve(extraSag);
                _line.SetPositions(_points);
                Color faded = color;
                faded.a = 1f - t;
                _line.startColor = faded;
                _line.endColor = faded;
                yield return null;
            }

            Destroy(gameObject);
        }

        public static void FillSag(Vector2 a, Vector2 b, float sag, Vector3[] points)
        {
            int last = points.Length - 1;
            for (int i = 0; i <= last; i++)
            {
                float t = last == 0 ? 0f : i / (float)last;
                Vector2 point = Vector2.Lerp(a, b, t);
                point.y -= 4f * t * (1f - t) * sag;
                points[i] = point;
            }
        }

        static Font BuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }

        void WriteCurve(float sag)
        {
            FillSag(_spec.A, _spec.B, sag, _points);
        }

        Vector2[] ColliderPoints()
        {
            var points = new Vector2[_points.Length];
            for (int i = 0; i < _points.Length; i++)
            {
                points[i] = _points[i];
            }

            return points;
        }

        Vector3 MidpointAt(float sag)
        {
            Vector2 point = Vector2.Lerp(_spec.A, _spec.B, 0.5f);
            point.y -= sag;
            return point;
        }

        void SpawnLabel(string message)
        {
            var host = new GameObject("Label");
            host.transform.position = MidpointAt(_spec.Sag) + new Vector2(0f, 0.4f);
            var mesh = host.AddComponent<TextMesh>();
            mesh.font = BuiltinFont();
            mesh.text = message;
            mesh.characterSize = 0.12f;
            mesh.fontSize = 48;
            mesh.anchor = TextAnchor.MiddleCenter;
            mesh.alignment = TextAlignment.Center;
            mesh.color = new Color(1f, 0.93f, 0.62f, 1f);
            mesh.GetComponent<MeshRenderer>().sortingOrder = 40;
            host.AddComponent<RisingCargo>();
        }

        static PhysicsMaterial2D _silkSurface;

        static PhysicsMaterial2D SilkSurface()
        {
            if (_silkSurface != null)
            {
                return _silkSurface;
            }

            _silkSurface = new PhysicsMaterial2D("Silk")
            {
                friction = 1f,
                bounciness = 0f
            };
            return _silkSurface;
        }

        sealed class RisingCargo : MonoBehaviour
        {
            float _life = 1.15f;

            void Update()
            {
                transform.position += Vector3.up * (1.3f * Time.deltaTime);
                _life -= Time.deltaTime;
                if (_life <= 0f)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
