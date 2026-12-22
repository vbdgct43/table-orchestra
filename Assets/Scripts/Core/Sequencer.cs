using System;

namespace TableOrchestra.Core
{
    public static class Sequencer
    {
        private static readonly int[] Pentatonic = { 0, 2, 4, 7, 9 };

        /// <summary>Distance from the centre picks the step in the bar.</summary>
        public static int Step(float x, float z, float radius, int steps)
        {
            float d = (float)Math.Sqrt(x * x + z * z) / radius;
            return Math.Min(steps - 1, (int)(Math.Max(0f, d) * steps));
        }

        /// <summary>Angle around the centre picks a note, returned as a pitch multiplier.</summary>
        public static float Pitch(float x, float z)
        {
            double turn = (Math.Atan2(z, x) + Math.PI) / (2 * Math.PI);
            int semitones = Pentatonic[Math.Min(4, (int)(turn * 5))];
            return (float)Math.Pow(2, semitones / 12.0);
        }
    }
}
