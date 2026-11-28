using UnityEngine;

namespace Silkspan.World
{
    public sealed class HookRing : MonoBehaviour
    {
        public Vector2 Point => transform.position;

        void Update()
        {
            float pulse = 0.5f + (Mathf.Sin((Time.time * 4f) + transform.position.x) * 0.05f);
            transform.localScale = new Vector3(pulse, pulse, 1f);
        }
    }
}
