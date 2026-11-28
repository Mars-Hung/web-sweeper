using System.Collections.Generic;
using UnityEngine;

namespace Silkspan.Web
{
    public enum DebrisKind
    {
        None = 0,
        Crate = 1,
        Cloth = 2,
        Wheel = 3
    }

    public enum TrappedKind
    {
        None = 0,
        Laundry = 1,
        CourierDrone = 2,
        Lantern = 3,
        SupplyCrate = 4
    }

    public sealed class WebStrandSpec
    {
        public Vector2 A;
        public Vector2 B;
        public float Thickness;
        public float Sag;
        public bool Sticky;
        public bool Blocking;
        public bool CrossesGap;
        public DebrisKind Debris;
        public TrappedKind Trapped;
        public Color Color;

        public float Length => Vector2.Distance(A, B);

        public float Mass => Thickness * Length;
    }

    public sealed class WebRecipe
    {
        public readonly List<WebStrandSpec> Strands = new List<WebStrandSpec>();

        public int BlockingCount { get; set; }

        public int TrappedCount { get; set; }

        public int DebrisCount { get; set; }

        public float TotalMass
        {
            get
            {
                float mass = 0f;
                for (int i = 0; i < Strands.Count; i++)
                {
                    mass += Strands[i].Mass;
                }

                return mass;
            }
        }
    }
}
