using Unity.Cinemachine;
using UnityEngine;

namespace AGame.Cameras
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CinemachineCamera), typeof(CinemachineThirdPersonFollow))]
    public sealed class CinemachineCameraOutput : MonoBehaviour
    {
        [SerializeField] private Transform playerRoot;
        [SerializeField] private Transform followPivot;
        [SerializeField] private float pivotHeight = 1.48f;

        internal void UpdatePivot(Quaternion rotation)
        {
            // Use the collision root so animated head movement never steers the view.
            followPivot.SetPositionAndRotation(playerRoot.position + Vector3.up * pivotHeight, rotation);
        }
    }
}
