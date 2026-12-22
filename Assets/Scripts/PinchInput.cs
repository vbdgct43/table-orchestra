using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Hands;

namespace TableOrchestra
{
    /// <summary>Follows the right hand (PICO hand tracking through XR Hands) and raises an event on pinch.</summary>
    public sealed class PinchInput : MonoBehaviour
    {
        [SerializeField] private Transform fingertip;
        [SerializeField] private UnityEvent<Vector3> pinched = new UnityEvent<Vector3>();

        public UnityEvent<Vector3> Pinched => pinched;

        private readonly List<XRHandSubsystem> _subsystems = new List<XRHandSubsystem>();
        private bool _wasPinching;

        private void Update()
        {
            SubsystemManager.GetSubsystems(_subsystems);
            if (_subsystems.Count == 0) return;
            var hand = _subsystems[0].rightHand;
            if (!hand.isTracked) return;
            if (!hand.GetJoint(XRHandJointID.IndexTip).TryGetPose(out var index)) return;
            if (!hand.GetJoint(XRHandJointID.ThumbTip).TryGetPose(out var thumb)) return;

            fingertip.localPosition = index.position;
            float gap = Vector3.Distance(index.position, thumb.position);
            bool pinching = gap < (_wasPinching ? 0.035f : 0.02f);
            if (pinching && !_wasPinching) pinched.Invoke(fingertip.position);
            _wasPinching = pinching;
        }
    }
}
