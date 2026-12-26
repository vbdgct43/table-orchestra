using UnityEngine;
using UnityEngine.XR;

namespace TableOrchestra
{
    /// <summary>Moves the camera with the headset.</summary>
    public sealed class HeadPose : MonoBehaviour
    {
        private void Update() => Apply();
        private void LateUpdate() => Apply();

        private void Apply()
        {
            var head = InputDevices.GetDeviceAtXRNode(XRNode.CenterEye);
            if (head.TryGetFeatureValue(CommonUsages.centerEyePosition, out var position)) transform.localPosition = position;
            if (head.TryGetFeatureValue(CommonUsages.centerEyeRotation, out var rotation)) transform.localRotation = rotation;
        }
    }
}
