using UnityEngine;

namespace ZeldasBook.Movement
{
    public sealed class CharacterMotor
    {
        private const float Gravity = -18f;
        private const float TerminalVelocity = -50f;
        private const float TurnSpeed = 720f;
        private readonly CharacterController controller;
        private float verticalSpeed;

        public CharacterMotor(CharacterController controller)
        {
            this.controller = controller;
        }

        public bool IsGrounded => controller.isGrounded;
        public Vector3 Velocity { get; private set; }

        // Desired velocity is in world space. Only the motor writes the body's transform.
        public void Simulate(Vector3 desiredVelocity, float jumpHeight, float dt)
        {
            if (dt <= 0f) return;

            var body = controller.transform;
            desiredVelocity.y = 0f;
            if (desiredVelocity.sqrMagnitude > 0.0001f)
            {
                var facing = Quaternion.LookRotation(desiredVelocity);
                body.rotation = Quaternion.RotateTowards(body.rotation, facing, TurnSpeed * dt);
            }

            var planar = new Vector3(Velocity.x, 0f, Velocity.z);
            float acceleration = IsGrounded ? 32f : 12f;
            planar = Vector3.MoveTowards(planar, desiredVelocity, acceleration * dt);

            if (IsGrounded)
                verticalSpeed = jumpHeight > 0f ? Mathf.Sqrt(-2f * Gravity * jumpHeight) : 0f;

            float verticalStep = Mathf.Max(TerminalVelocity, verticalSpeed + Gravity * dt * 0.5f);
            verticalSpeed = Mathf.Max(TerminalVelocity, verticalSpeed + Gravity * dt);
            // Follow downhill surfaces without carrying the adhesion force off a ledge.
            if (IsGrounded && jumpHeight <= 0f)
                verticalStep = -Mathf.Max(2f, planar.magnitude);

            var before = body.position;
            var hits = controller.Move((planar + Vector3.up * verticalStep) * dt);
            Velocity = (body.position - before) / dt;
            if ((hits & (CollisionFlags.Above | CollisionFlags.Below)) != 0)
                verticalSpeed = 0f;
        }
    }
}
