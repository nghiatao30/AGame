using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AGame.Player
{
    public sealed class PlayerInputReader : IDisposable
    {
        private readonly InputActionMap map;
        private readonly InputAction move;
        private readonly InputAction look;
        private readonly InputAction sprint;
        private readonly InputAction jump;
        private readonly CursorLockMode previousLock;
        private readonly bool previousVisibility;

        public PlayerInputReader(InputActionAsset controls)
        {
            // Only enable the player's private copy. The shared asset stays untouched.
            map = controls.FindActionMap("Player", true).Clone();
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            sprint = map.FindAction("Sprint", true);
            jump = map.FindAction("Jump", true);
            map.Enable();
            previousLock = Cursor.lockState;
            previousVisibility = Cursor.visible;
            SetCapture(true);
        }

        public Vector2 Move => move.ReadValue<Vector2>();
        public bool Sprint => sprint.ReadValue<float>() >= 0.5f;
        public bool JumpPressed => jump.WasPressedThisFrame();
        public bool PointerLook => look.activeControl?.device is Pointer;

        public Vector2 ReadLook()
        {
            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                SetCapture(false);
            else if (Mouse.current?.leftButton.wasPressedThisFrame == true)
                SetCapture(true);

            if (PointerLook && Cursor.lockState != CursorLockMode.Locked)
                return Vector2.zero;

            return look.ReadValue<Vector2>();
        }

        private static void SetCapture(bool capture)
        {
            Cursor.lockState = capture ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !capture;
        }

        public void Dispose()
        {
            map.Disable();
            map.Dispose();
            Cursor.lockState = previousLock;
            Cursor.visible = previousVisibility;
        }
    }
}
