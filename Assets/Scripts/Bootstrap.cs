using UnityEngine;

namespace TableOrchestra
{
    /// <summary>Builds the instrument at start-up, so the scene only needs a camera and this component.</summary>
    public sealed class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Camera headCamera;
        [SerializeField] private Material glow;

        private void Start()
        {
            var fingertip = Ball("Fingertip", 0.015f, new Color(1f, 1f, 1f, 1f));

            var input = gameObject.AddComponent<PinchInput>();
            input.Configure(fingertip.transform);

            var ringObject = new GameObject("Ring");
            ringObject.SetActive(false);
            var line = ringObject.AddComponent<LineRenderer>();
            line.sharedMaterial = glow;
            line.startColor = line.endColor = new Color(0.4f, 0.8f, 1f);
            line.positionCount = 0;
            var visual = ringObject.AddComponent<RingVisual>();
            var ring = ringObject.AddComponent<SeedRing>();
            var seed = Ball("Seed", 0.03f, new Color(1f, 0.75f, 0.2f));
            var voice = seed.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.clip = Pluck();
            seed.SetActive(false);
            ring.Configure(voice, visual);
            ringObject.SetActive(true);

            var hint = new GameObject("Hint").AddComponent<TextMesh>();
            hint.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            hint.GetComponent<MeshRenderer>().sharedMaterial = hint.font.material;
            hint.anchor = TextAnchor.MiddleCenter;
            hint.alignment = TextAlignment.Center;
            hint.fontSize = 64;
            hint.characterSize = 0.004f;
            hint.transform.position = new Vector3(0f, 0f, 1f);

            var placement = new GameObject("Placement");
            placement.SetActive(false);
            var table = placement.AddComponent<TablePlacement>();
            table.Configure(input, ring, headCamera, hint);
            placement.SetActive(true);
        }

        private GameObject Ball(string title, float size, Color colour)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = title;
            Destroy(ball.GetComponent<Collider>());
            ball.transform.localScale = Vector3.one * size;
            var renderer = ball.GetComponent<Renderer>();
            renderer.material = glow;
            renderer.material.color = colour;
            return ball;
        }

        private static AudioClip Pluck()
        {
            const int rate = 44100;
            var samples = new float[rate / 2];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = i / (float)rate;
                samples[i] = Mathf.Sin(2f * Mathf.PI * 261.63f * t) * Mathf.Exp(-7f * t) * 0.6f;
            }
            var clip = AudioClip.Create("Pluck", samples.Length, 1, rate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
