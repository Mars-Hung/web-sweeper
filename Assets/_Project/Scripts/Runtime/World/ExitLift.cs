using Silkspan.Game;
using Silkspan.Player;
using UnityEngine;

namespace Silkspan.World
{
    /// <summary>
    /// Service lift on the last roof. The shift ends here once the clean quota is met.
    /// </summary>
    public sealed class ExitLift : MonoBehaviour
    {
        GameSession _session;

        public void Bind(GameSession session)
        {
            _session = session;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_session == null)
            {
                return;
            }

            if (other.GetComponent<SweeperController>() != null)
            {
                _session.TryFinishAtLift();
            }
        }
    }
}
