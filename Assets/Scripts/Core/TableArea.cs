using System;

namespace TableOrchestra.Core
{
    /// <summary>A round play area on a real table: first pinch is the centre, second sets the edge.</summary>
    public sealed class TableArea
    {
        public const float MinRadius = 0.15f;
        public const float MaxRadius = 0.8f;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float Z { get; private set; }
        public float Radius { get; private set; }
        public bool HasCentre { get; private set; }
        public bool Ready { get; private set; }

        public void SetCentre(float x, float y, float z)
        {
            X = x; Y = y; Z = z;
            HasCentre = true;
            Ready = false;
        }

        public void SetEdge(float x, float z)
        {
            if (!HasCentre) throw new InvalidOperationException("Set the centre first.");
            float dx = x - X, dz = z - Z;
            float d = (float)Math.Sqrt(dx * dx + dz * dz);
            Radius = Math.Max(MinRadius, Math.Min(MaxRadius, d));
            Ready = true;
        }

        public bool Contains(float x, float z)
        {
            float dx = x - X, dz = z - Z;
            return Ready && dx * dx + dz * dz <= Radius * Radius;
        }
    }
}
