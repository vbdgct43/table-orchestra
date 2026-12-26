using System.Collections.Generic;
using TableOrchestra.Core;
using UnityEngine;

namespace TableOrchestra
{
    /// <summary>Sweeps the ring outward and plays each seed when its step comes round.</summary>
    public sealed class SeedRing : MonoBehaviour
    {
        [SerializeField] private AudioSource seedPrefab;
        [SerializeField] private RingVisual visual;
        [SerializeField] private float radius = 0.4f;
        [SerializeField] private float barSeconds = 2.4f;
        private const int Steps = 8;

        private readonly List<(AudioSource Source, int Step)> _seeds = new List<(AudioSource, int)>();
        private int _last = -1;
        private bool _playing;

        public void Configure(AudioSource prefab, RingVisual ringVisual)
        {
            seedPrefab = prefab;
            visual = ringVisual;
        }

        public void Begin(Vector3 centre, float tableRadius)
        {
            transform.SetPositionAndRotation(centre, Quaternion.identity);
            radius = tableRadius;
            _playing = true;
        }

        public void Plant(Vector3 world)
        {
            var local = transform.InverseTransformPoint(world);
            var seed = Instantiate(seedPrefab, world, Quaternion.identity, transform);
            seed.gameObject.SetActive(true);
            seed.pitch = Sequencer.Pitch(local.x, local.z);
            _seeds.Add((seed, Sequencer.Step(local.x, local.z, radius, Steps)));
        }

        private void Update()
        {
            if (!_playing) return;
            float bar = Time.time / barSeconds % 1f;
            if (visual != null) visual.Draw(bar * radius);
            int step = (int)(bar * Steps) % Steps;
            if (step == _last) return;
            _last = step;
            foreach (var seed in _seeds)
                if (seed.Step == step) seed.Source.Play();
        }
    }
}
