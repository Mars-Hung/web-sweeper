using System;
using System.Collections.Generic;
using Silkspan.Player;
using UnityEngine;

namespace Silkspan.Web
{
    public sealed class WebCleanupTracker : MonoBehaviour
    {
        readonly List<WebStrand> _strands = new List<WebStrand>();
        float _totalMass;
        float _clearedMass;
        int _remaining;
        SweeperController _sweeper;

        public float CleanPercent => _totalMass <= 0.001f ? 100f : (_clearedMass / _totalMass) * 100f;

        public int Remaining => _remaining;

        public int Total => _strands.Count;

        public event Action<WebStrand> StrandCleared;

        public void Register(WebStrand strand)
        {
            if (strand == null)
            {
                return;
            }

            _strands.Add(strand);
            _totalMass += strand.Mass;
            _remaining++;
            strand.Cleared += OnCleared;
        }

        void Update()
        {
            if (_remaining <= 0 || _remaining > 8)
            {
                return;
            }

            if (_sweeper == null)
            {
                _sweeper = FindAnyObjectByType<SweeperController>();
            }

            if (_sweeper == null)
            {
                return;
            }

            WebStrand closest = null;
            float best = float.MaxValue;
            Vector2 origin = _sweeper.Chest;
            for (int i = 0; i < _strands.Count; i++)
            {
                WebStrand strand = _strands[i];
                if (strand == null || strand.IsCleared)
                {
                    continue;
                }

                float distance = Vector2.Distance(origin, strand.Midpoint);
                if (distance < best)
                {
                    best = distance;
                    closest = strand;
                }
            }

            for (int i = 0; i < _strands.Count; i++)
            {
                WebStrand strand = _strands[i];
                if (strand != null && !strand.IsCleared)
                {
                    strand.SetHighlighted(strand == closest);
                }
            }
        }

        void OnCleared(WebStrand strand)
        {
            _clearedMass += strand.Mass;
            _remaining = Mathf.Max(0, _remaining - 1);
            StrandCleared?.Invoke(strand);
        }
    }
}
