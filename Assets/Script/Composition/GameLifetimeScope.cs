using UnityEngine.InputSystem;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace AGame.Composition
{
    // This standalone test scene supplies its own root for direct Play Mode entry.
    [DefaultExecutionOrder(-5300)]
    public sealed class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private InputActionAsset controls;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterInstance(controls);
        }
    }
}
