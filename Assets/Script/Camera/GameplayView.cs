using UnityEngine;

namespace AGame.Cameras
{
    public sealed class GameplayView
    {
        internal const float InitialPitch = 12f;
        private float pitchDegrees = InitialPitch;

        public float HeadingDegrees { get; private set; }
        public Quaternion Rotation => Quaternion.Euler(pitchDegrees, HeadingDegrees, 0f);

        public void UpdateLook(Vector2 look, bool isMouse, float dt)
        {
            // StarterAssets Look inverts Y and reports mouse degrees or stick degrees/second.
            Vector2 delta = isMouse ? look : look * dt;
            HeadingDegrees = Mathf.Repeat(HeadingDegrees + delta.x, 360f);
            pitchDegrees = Mathf.Clamp(pitchDegrees + delta.y, -35f, 70f);
        }
    }
}
