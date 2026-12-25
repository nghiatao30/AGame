using VContainer.Unity;

namespace AGame.Cameras
{
    public sealed class CameraDirector : ILateTickable
    {
        private readonly GameplayView view;
        private readonly CinemachineCameraOutput output;

        public CameraDirector(GameplayView view, CinemachineCameraOutput output)
        {
            this.view = view;
            this.output = output;
        }

        public void LateTick()
        {
            // Run after the motor and before CinemachineBrain's LateUpdate.
            output.UpdatePivot(view.Rotation);
        }
    }
}
