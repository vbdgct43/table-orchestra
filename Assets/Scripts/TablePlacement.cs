using ByteDance.PICO.XR;
using TableOrchestra.Core;
using UnityEngine;

namespace TableOrchestra
{
    /// <summary>Turns passthrough on and places the instrument on the real table with two pinches.</summary>
    public sealed class TablePlacement : MonoBehaviour
    {
        [SerializeField] private PinchInput input;
        [SerializeField] private SeedRing ring;
        [SerializeField] private Camera headCamera;

        [SerializeField] private TextMesh hint;

        private readonly TableArea _area = new TableArea();

        public void Configure(PinchInput pinchInput, SeedRing seedRing, Camera camera, TextMesh label)
        {
            input = pinchInput;
            ring = seedRing;
            headCamera = camera;
            hint = label;
        }

        private void Say(string text)
        {
            if (hint != null) hint.text = text;
        }

        private void OnEnable()
        {
            input.Pinched.AddListener(OnPinch);
            ShowRoom(true);
            Say("Pinch or pull the trigger\nat the centre of your table");
        }

        private void OnDisable() => input.Pinched.RemoveListener(OnPinch);

        private void OnApplicationPause(bool paused)
        {
            if (!paused) ShowRoom(true);
        }

        private void ShowRoom(bool on)
        {
            headCamera.clearFlags = CameraClearFlags.SolidColor;
            headCamera.backgroundColor = Color.clear;
            PXR_Manager.EnableVideoSeeThrough = on;
        }

        private void OnPinch(Vector3 world)
        {
            if (_area.Ready)
            {
                if (_area.Contains(world.x, world.z)) ring.Plant(world);
            }
            else if (!_area.HasCentre)
            {
                _area.SetCentre(world.x, world.y, world.z);
                Say("Now pinch at the edge");
            }
            else
            {
                _area.SetEdge(world.x, world.z);
                ring.Begin(new Vector3(_area.X, _area.Y, _area.Z), _area.Radius);
                Say("Pinch inside the ring to plant a seed");
            }
        }
    }
}
