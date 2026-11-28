using Silkspan.Game;
using Silkspan.Web;
using Silkspan.World;
using UnityEngine;

namespace Silkspan.Player
{
    /// <summary>
    /// Solvent lance. Hold the left mouse button and the beam dissolves the first
    /// silk strand along the aim. Thick battle silk simply takes longer.
    /// </summary>
    public sealed class SolventCutter : MonoBehaviour
    {
        const float Range = 6.8f;
        const float DamagePerSecond = 4.6f;

        SweeperController _sweeper;
        LineRenderer _beam;
        Transform _reticle;
        float _snipCooldown;

        void Awake()
        {
            _sweeper = GetComponent<SweeperController>();
        }

        void Update()
        {
            if (_sweeper.Session != null && _sweeper.Session.Phase != ShiftPhase.Playing)
            {
                SetBeam(false, Vector3.zero, Vector3.zero, false);
                return;
            }

            Vector2 origin = _sweeper.Chest;
            Vector2 direction = _sweeper.AimDirection;
            Vector2 end = origin + (direction * Range);
            bool hitting = false;
            RaycastHit2D hit = Physics2D.CircleCast(origin + (direction * 0.35f), 0.2f, direction, Range - 0.35f, GameLayers.WebMask);
            if (hit.collider != null)
            {
                end = hit.point;
            }

            bool spraying = Input.GetMouseButton(0);
            if (spraying && hit.collider != null)
            {
                WebStrand strand = hit.collider.GetComponent<WebStrand>();
                if (strand != null && !strand.IsCleared)
                {
                    hitting = true;
                    strand.ApplySolvent(DamagePerSecond * Time.deltaTime);
                    _snipCooldown -= Time.deltaTime;
                    if (_snipCooldown <= 0f)
                    {
                        ShiftAudio.Snip();
                        _snipCooldown = 0.09f;
                    }
                }
            }
            else
            {
                _snipCooldown = 0f;
            }

            SetBeam(spraying, origin, end, hitting);
            PlaceReticle(end, hitting);
        }

        void SetBeam(bool enabled, Vector3 start, Vector3 end, bool hitting)
        {
            if (!enabled)
            {
                if (_beam != null)
                {
                    _beam.enabled = false;
                }

                return;
            }

            if (_beam == null)
            {
                var host = new GameObject("SolventBeam");
                _beam = host.AddComponent<LineRenderer>();
                _beam.material = PlaceholderSprites.LineMaterial();
                _beam.positionCount = 2;
                _beam.startWidth = 0.07f;
                _beam.endWidth = 0.03f;
                _beam.numCapVertices = 3;
                _beam.useWorldSpace = true;
                _beam.sortingOrder = 30;
            }

            _beam.enabled = true;
            _beam.SetPosition(0, start);
            _beam.SetPosition(1, end);
            Color color = hitting
                ? new Color(0.7f, 1f, 0.85f, 0.9f)
                : new Color(0.55f, 0.9f, 0.85f, 0.35f);
            _beam.startColor = color;
            _beam.endColor = color;
        }

        void PlaceReticle(Vector2 point, bool hitting)
        {
            if (_reticle == null)
            {
                var host = new GameObject("Reticle");
                var renderer = host.AddComponent<SpriteRenderer>();
                renderer.sprite = PlaceholderSprites.Hook();
                renderer.sharedMaterial = PlaceholderSprites.LineMaterial();
                renderer.sortingOrder = 32;
                host.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
                _reticle = host.transform;
            }

            _reticle.position = point;
            var sprite = _reticle.GetComponent<SpriteRenderer>();
            sprite.color = hitting ? new Color(0.6f, 1f, 0.7f, 1f) : new Color(1f, 0.95f, 0.8f, 0.8f);
        }
    }
}
