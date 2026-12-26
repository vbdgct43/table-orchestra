using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

namespace TableOrchestra
{
    /// <summary>Raises an event on a right-hand pinch (XR Hands), or on the controller trigger.</summary>
    public sealed class PinchInput : MonoBehaviour
    {
        [SerializeField] private Transform fingertip;
        [SerializeField] private UnityEvent<Vector3> pinched = new UnityEvent<Vector3>();

        public UnityEvent<Vector3> Pinched => pinched;

        private readonly List<XRHandSubsystem> _subsystems = new List<XRHandSubsystem>();
        private bool _wasPinching;
        private bool _wasTriggering;

        public void Configure(Transform tip) => fingertip = tip;

        private void Update()
        {
            SubsystemManager.GetSubsystems(_subsystems);
            if (_subsystems.Count == 0 || !_subsystems[0].rightHand.isTracked)
            {
                FollowController();
                return;
            }
            var hand = _subsystems[0].rightHand;
            if (!hand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out var index)) return;
            if (!hand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out var thumb)) return;

            fingertip.localPosition = index.position;
            float gap = Vector3.Distance(index.position, thumb.position);
            bool pinching = gap < (_wasPinching ? 0.035f : 0.02f);
            if (pinching && !_wasPinching) pinched.Invoke(fingertip.position);
            _wasPinching = pinching;
        }

        private void FollowController()
        {
            var controller = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            if (!controller.TryGetFeatureValue(CommonUsages.devicePosition, out var position)) return;
            fingertip.localPosition = position;
            controller.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed);
            if (pressed && !_wasTriggering) pinched.Invoke(fingertip.position);
            _wasTriggering = pressed;
        }
    }
}
