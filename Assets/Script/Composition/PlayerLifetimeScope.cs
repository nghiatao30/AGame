using AGame.Cameras;
using AGame.Player;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using ZeldasBook.Movement;

namespace AGame.Composition
{
    [DefaultExecutionOrder(-5100)]
    public sealed class PlayerLifetimeScope : LifetimeScope
    {
        [SerializeField] private SceneLifetimeScope scene;
        [SerializeField] private CharacterController body;
        [SerializeField] private Animator animator;

        protected override LifetimeScope FindParent() => scene;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(body);
            builder.RegisterComponent(animator);
            builder.Register<PlayerInputReader>(Lifetime.Singleton);
            builder.Register<GameplayView>(Lifetime.Singleton);
            builder.Register<CharacterMotor>(Lifetime.Scoped);
            builder.Register<LocomotionController>(Lifetime.Scoped);
            builder.RegisterEntryPoint<PlayerGameplayLoop>();
            builder.RegisterEntryPoint<CameraDirector>();
        }
    }
}
