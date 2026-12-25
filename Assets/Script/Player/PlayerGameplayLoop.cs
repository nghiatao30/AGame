using AGame.Cameras;
using UnityEngine;
using VContainer.Unity;

namespace AGame.Player
{
    public sealed class PlayerGameplayLoop : ITickable
    {
        private readonly PlayerInputReader input;
        private readonly GameplayView view;
        private readonly LocomotionController locomotion;

        public PlayerGameplayLoop(PlayerInputReader input, GameplayView view, LocomotionController locomotion)
        {
            this.input = input;
            this.view = view;
            this.locomotion = locomotion;
        }

        public void Tick()
        {
            float dt = Time.deltaTime;
            view.UpdateLook(input.ReadLook(), input.PointerLook, dt);
            locomotion.Simulate(input.Move, view.HeadingDegrees, input.Sprint, input.JumpPressed, dt);
        }
    }
}
