using AGame.Cameras;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace AGame.Composition
{
    [DefaultExecutionOrder(-5200)]
    public sealed class SceneLifetimeScope : LifetimeScope
    {
        [SerializeField] private GameLifetimeScope game;
        [SerializeField] private CinemachineCameraOutput cameraOutput;

        protected override LifetimeScope FindParent() => game;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(cameraOutput);
        }
    }
}
