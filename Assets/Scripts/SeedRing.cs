using System.Collections.Generic;
using TableOrchestra.Core;
using UnityEngine;

namespace TableOrchestra
{
    /// <summary>Sweeps the ring outward and plays each seed when its step comes round.</summary>
    public sealed class SeedRing : MonoBehaviour
    {
        [SerializeField] private AudioSource seedPrefab;
        [SerializeField] private float radius = 0.4f;
        [SerializeField] private float barSeconds = 2.4f;
        private const int Steps = 8;

        private readonly List<(AudioSource Source, int Step)> _seeds = new List<(AudioSource, int)>();
        private int _last = -1;

        public void Plant(Vector3 world)
        {
            var local = transform.InverseTransformPoint(world);
            var seed = Instantiate(seedPrefab, world, Quaternion.identity, transform);
            seed.pitch = Sequencer.Pitch(local.x, local.z);
            _seeds.Add((seed, Sequencer.Step(local.x, local.z, radius, Steps)));
        }

        private void Update()
        {
            int step = (int)(Time.time / barSeconds * Steps) % Steps;
            if (step == _last) return;
            _last = step;
            foreach (var seed in _seeds)
                if (seed.Step == step) seed.Source.Play();
        }
    }
}
