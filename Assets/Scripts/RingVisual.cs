using UnityEngine;

namespace TableOrchestra
{
    /// <summary>Draws the ring of light that sweeps out across the table.</summary>
    [RequireComponent(typeof(LineRenderer))]
    public sealed class RingVisual : MonoBehaviour
    {
        private const int Points = 64;
        private LineRenderer _line;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.useWorldSpace = false;
            _line.loop = true;
            _line.positionCount = Points;
            _line.widthMultiplier = 0.005f;
        }

        public void Draw(float radius)
        {
            for (int i = 0; i < Points; i++)
            {
                float a = i * Mathf.PI * 2f / Points;
                _line.SetPosition(i, new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius));
            }
        }
    }
}
