using Silkspan.Game;
using UnityEngine;

namespace Silkspan.Player
{
    /// <summary>
    /// Qiu Luo on the rooftops. Walk, jump, a short compressor hover, and a slow
    /// if fresh silk sticks to the suit. The span hook takes over velocity while attached.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class SweeperController : MonoBehaviour
    {
        const float MoveSpeed = 7.4f;
        const float JumpSpeed = 12.5f;
        const float CoyoteTime = 0.12f;
        const float JumpBufferTime = 0.12f;
        const float MaxFuel = 1.7f;

        Rigidbody2D _body;
        SpriteRenderer _renderer;
        SpanHook _hook;
        float _coyote = CoyoteTime;
        float _jumpBuffer;
        float _fuel = MaxFuel;
        float _slowUntil;
        Vector2 _lastSafe;
        bool _grounded;

        public GameSession Session { get; set; }

        public int Facing { get; private set; } = 1;

        public Vector2 AimDirection { get; private set; } = Vector2.right;

        public Vector2 Chest => (Vector2)transform.position + (Vector2.up * 0.85f);

        public float FuelFraction => _fuel / MaxFuel;

        public bool IsHovering { get; private set; }

        public bool IsGrounded => _grounded;

        void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _renderer = GetComponent<SpriteRenderer>();
            _hook = GetComponent<SpanHook>();
            _lastSafe = _body.position;
        }

        void Update()
        {
            if (Session != null && Session.Phase != ShiftPhase.Playing)
            {
                return;
            }

            UpdateAim();
            bool attached = _hook != null && _hook.IsAttached;
            ReadJumpBuffer();
            UpdateGrounded();
            if (!attached)
            {
                ApplyMove();
                ApplyJump();
                ApplyHover();
            }

            if (transform.position.y < -6f)
            {
                Respawn();
            }

            if (_renderer != null)
            {
                _renderer.flipX = Facing < 0;
            }

            if (_hook == null || !_hook.IsAttached)
            {
                Vector2 velocity = _body.linearVelocity;
                if (velocity.sqrMagnitude > 36f * 36f)
                {
                    _body.linearVelocity = velocity.normalized * 36f;
                }
            }
        }

        public void ApplySlow(float seconds)
        {
            _slowUntil = Mathf.Max(_slowUntil, Time.time + seconds);
        }

        public void BoostFromHook()
        {
            _jumpBuffer = 0f;
            _coyote = 0f;
            Vector2 velocity = _body.linearVelocity;
            velocity.y = JumpSpeed * 0.82f;
            velocity.x += Facing * 2.2f;
            _body.linearVelocity = velocity;
            _body.gravityScale = 1f;
        }

        public void RememberSafePoint()
        {
            _lastSafe = _body.position;
        }

        void UpdateAim()
        {
            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            float depth = Mathf.Abs(camera.transform.position.z);
            Vector3 world = camera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, depth));
            Vector2 aim = (Vector2)world - Chest;
            if (aim.sqrMagnitude < 0.04f)
            {
                aim = new Vector2(Facing, 0.15f);
            }

            AimDirection = aim.normalized;
            if (Mathf.Abs(aim.x) > 0.2f)
            {
                Facing = aim.x >= 0f ? 1 : -1;
            }
        }

        void ReadJumpBuffer()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _jumpBuffer = JumpBufferTime;
            }
            else
            {
                _jumpBuffer -= Time.deltaTime;
            }
        }

        void UpdateGrounded()
        {
            RaycastHit2D hit = Physics2D.BoxCast(
                _body.position + (Vector2.up * 0.18f),
                new Vector2(0.38f, 0.08f),
                0f,
                Vector2.down,
                0.2f,
                GameLayers.GroundMask);
            bool wasGrounded = _grounded;
            _grounded = hit.collider != null && _body.linearVelocity.y <= 0.6f;
            if (_grounded)
            {
                _coyote = CoyoteTime;
                if (hit.collider.gameObject.layer == GameLayers.Building)
                {
                    _lastSafe = _body.position;
                }
            }
            else if (wasGrounded)
            {
                _coyote = CoyoteTime;
            }
            else
            {
                _coyote -= Time.deltaTime;
            }
        }

        void ApplyMove()
        {
            float input = Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(input) > 0.01f)
            {
                Facing = input > 0f ? 1 : -1;
            }

            float scale = Time.time < _slowUntil ? 0.42f : 1f;
            Vector2 velocity = _body.linearVelocity;
            velocity.x = input * MoveSpeed * scale;
            _body.linearVelocity = velocity;
        }

        void ApplyJump()
        {
            if (_jumpBuffer <= 0f || (_coyote <= 0f && !_grounded))
            {
                return;
            }

            _jumpBuffer = 0f;
            _coyote = 0f;
            _grounded = false;
            Vector2 velocity = _body.linearVelocity;
            velocity.y = JumpSpeed;
            _body.linearVelocity = velocity;
        }

        void ApplyHover()
        {
            bool wantHover = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && !_grounded;
            if (wantHover && _fuel > 0f)
            {
                _fuel -= Time.deltaTime;
                _body.gravityScale = 0.28f;
                Vector2 velocity = _body.linearVelocity;
                if (velocity.y < 3.1f)
                {
                    velocity.y = 3.1f;
                    _body.linearVelocity = velocity;
                }

                IsHovering = true;
                return;
            }

            _body.gravityScale = 1f;
            IsHovering = false;
            if (_grounded)
            {
                _fuel = Mathf.MoveTowards(_fuel, MaxFuel, Time.deltaTime * 0.75f);
            }
        }

        void Respawn()
        {
            _body.position = _lastSafe + (Vector2.up * 0.2f);
            _body.linearVelocity = Vector2.zero;
            _body.gravityScale = 1f;
            if (_hook != null)
            {
                _hook.Release();
            }

            Session?.PenalizeFall();
        }
    }
}
