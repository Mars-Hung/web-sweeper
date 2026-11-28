using Silkspan.Game;
using Silkspan.World;
using UnityEngine;

namespace Silkspan.Player
{
    /// <summary>
    /// Bureau span hook: a zip-line to the nearest roof ring along the reticle.
    /// Right mouse toggles it. Space lets go with a hop.
    /// </summary>
    public sealed class SpanHook : MonoBehaviour
    {
        const float MaxRange = 13.5f;
        const float MaxAngle = 26f;
        const float ZipSpeed = 16f;

        Rigidbody2D _body;
        SweeperController _sweeper;
        LineRenderer _line;
        HookRing _target;

        public bool IsAttached => _target != null;

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _sweeper = GetComponent<SweeperController>();
        }

        void LateUpdate()
        {
            if (_sweeper.Session != null && _sweeper.Session.Phase != ShiftPhase.Playing)
            {
                if (IsAttached)
                {
                    Release();
                }

                return;
            }

            bool toggle = Input.GetMouseButtonDown(1);
            bool drop = Input.GetKeyDown(KeyCode.E);
            bool hop = Input.GetKeyDown(KeyCode.Space);
            if (IsAttached && (toggle || drop || hop))
            {
                Release();
                if (hop)
                {
                    _sweeper.BoostFromHook();
                }

                return;
            }

            if (IsAttached)
            {
                Reel();
                return;
            }

            if (toggle)
            {
                TryAttach();
            }
        }

        public void Release()
        {
            _target = null;
            _body.gravityScale = 1f;
            if (_line != null)
            {
                _line.enabled = false;
            }
        }

        void TryAttach()
        {
            HookRing[] rings = FindObjectsByType<HookRing>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            Vector2 origin = _sweeper.Chest;
            Vector2 aim = _sweeper.AimDirection;
            HookRing best = null;
            float bestScore = float.MaxValue;
            for (int i = 0; i < rings.Length; i++)
            {
                HookRing ring = rings[i];
                Vector2 to = ring.Point - origin;
                float distance = to.magnitude;
                if (distance < 0.6f || distance > MaxRange)
                {
                    continue;
                }

                float angle = Vector2.Angle(aim, to);
                if (angle > MaxAngle)
                {
                    continue;
                }

                float score = (angle * 0.12f) + distance;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = ring;
                }
            }

            if (best == null)
            {
                return;
            }

            _target = best;
            ShiftAudio.Hook();
            EnsureLine();
        }

        void Reel()
        {
            Vector2 to = _target.Point - _body.position;
            if (to.magnitude <= 0.45f)
            {
                _body.linearVelocity = Vector2.zero;
                _body.gravityScale = 0.15f;
            }
            else
            {
                _body.gravityScale = 0f;
                _body.linearVelocity = to.normalized * ZipSpeed;
            }

            EnsureLine();
            _line.enabled = true;
            _line.SetPosition(0, _sweeper.Chest);
            _line.SetPosition(1, _target.Point);
        }

        void EnsureLine()
        {
            if (_line != null)
            {
                return;
            }

            _line = gameObject.AddComponent<LineRenderer>();
            _line.material = PlaceholderSprites.LineMaterial();
            _line.positionCount = 2;
            _line.startWidth = 0.045f;
            _line.endWidth = 0.045f;
            _line.numCapVertices = 2;
            _line.useWorldSpace = true;
            _line.sortingOrder = 28;
            Color teal = new Color(0.45f, 0.95f, 0.86f, 0.9f);
            _line.startColor = teal;
            _line.endColor = teal;
        }
    }
}
