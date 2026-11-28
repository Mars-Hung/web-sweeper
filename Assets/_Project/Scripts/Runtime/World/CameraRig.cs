using UnityEngine;

namespace Silkspan.World
{
    public sealed class CameraRig : MonoBehaviour
    {
        public Transform Target;
        public Vector2 Min;
        public Vector2 Max;
        float _shake;

        public void AddShake(float amount)
        {
            _shake = Mathf.Max(_shake, amount);
        }

        void LateUpdate()
        {
            if (Target == null)
            {
                return;
            }

            var want = new Vector3(Target.position.x + 1.1f, Target.position.y + 1.35f, -10f);
            want.x = Mathf.Clamp(want.x, Min.x, Max.x);
            want.y = Mathf.Clamp(want.y, Min.y, Max.y);
            float follow = 1f - Mathf.Exp(-6.5f * Time.deltaTime);
            Vector3 next = Vector3.Lerp(transform.position, want, follow);
            if (_shake > 0.001f)
            {
                next += (Vector3)(Random.insideUnitCircle * _shake);
                _shake = Mathf.MoveTowards(_shake, 0f, Time.deltaTime * 1.6f);
            }

            next.z = -10f;
            transform.position = next;
        }
    }
}
