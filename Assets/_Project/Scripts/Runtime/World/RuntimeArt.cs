using System.Collections.Generic;
using UnityEngine;

namespace Silkspan.World
{
    /// <summary>
    /// Owns textures and sprites created for one scene so they do not leak across loads.
    /// </summary>
    public sealed class RuntimeArt : MonoBehaviour
    {
        readonly List<Object> _owned = new List<Object>();

        public void Own(Object asset)
        {
            if (asset != null)
            {
                _owned.Add(asset);
            }
        }

        void OnDestroy()
        {
            for (int i = 0; i < _owned.Count; i++)
            {
                if (_owned[i] != null)
                {
                    Destroy(_owned[i]);
                }
            }

            _owned.Clear();
        }
    }
}
