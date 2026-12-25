using UnityEngine;
using ZeldasBook.Movement;

namespace AGame.Player
{
    public sealed class LocomotionController
    {
        private const float WalkSpeed = 2f;
        private const float SprintSpeed = 6f;
        private const float JumpHeight = 1.2f;
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int MotionSpeed = Animator.StringToHash("MotionSpeed");
        private static readonly int Grounded = Animator.StringToHash("Grounded");
        private static readonly int Jump = Animator.StringToHash("Jump");
        private static readonly int FreeFall = Animator.StringToHash("FreeFall");

        private readonly CharacterMotor motor;
        private readonly Animator animator;
        private float jumpBuffer;
        private float airborneTime;

        public LocomotionController(CharacterMotor motor, Animator animator)
        {
            this.motor = motor;
            this.animator = animator;
            // The Starter Assets clips send sound events to their original controller.
            animator.fireEvents = false;
        }

        public void Simulate(Vector2 move, float headingDegrees, bool sprint, bool jumpPressed, float dt)
        {
            if (dt <= 0f) return;

            var input = Vector2.ClampMagnitude(move, 1f);
            var heading = Quaternion.AngleAxis(headingDegrees, Vector3.up);
            var direction = heading * new Vector3(input.x, 0f, input.y);

            jumpBuffer = jumpPressed ? 0.12f : Mathf.Max(0f, jumpBuffer - dt);
            bool takeOff = jumpBuffer > 0f && motor.IsGrounded;
            if (takeOff) jumpBuffer = 0f;
            motor.Simulate(direction * (sprint ? SprintSpeed : WalkSpeed), takeOff ? JumpHeight : 0f, dt);

            var velocity = motor.Velocity;
            float speed = new Vector2(velocity.x, velocity.z).magnitude;
            airborneTime = motor.IsGrounded ? 0f : airborneTime + dt;
            bool falling = airborneTime > 0.12f && velocity.y <= 0f;
            animator.SetFloat(Speed, speed, 0.07f, dt);
            animator.SetFloat(MotionSpeed, 1f);
            animator.SetBool(Grounded, motor.IsGrounded);
            animator.SetBool(Jump, !motor.IsGrounded && velocity.y > 0f);
            animator.SetBool(FreeFall, falling);
        }
    }
}
