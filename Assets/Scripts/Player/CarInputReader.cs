using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DriftMaster.Player
{
    /// <summary>
    /// Reads and provides drift/steer input state and transitions for the player car.
    /// Decouples hardware input (mouse, touch, or InputAction) from car physics and audio.
    /// </summary>
    [DisallowMultipleComponent]
    public class CarInputReader : MonoBehaviour
    {
        [Header("Optional Input Action")]
        [Tooltip("Optional InputActionReference for steering/drifting. If not set, falls back to mouse/touchscreen pointer.")]
        [SerializeField] private InputActionReference steerAction;

        /// <summary>
        /// True while the drift/turn input is actively held down.
        /// </summary>
        public bool IsSteerHeld { get; private set; }

        /// <summary>
        /// Invoked on the exact frame the steer input begins (press down / touch start).
        /// </summary>
        public event Action SteerStarted;

        /// <summary>
        /// Invoked on the exact frame the steer input ends (release / touch end).
        /// </summary>
        public event Action SteerCanceled;

        private void OnEnable()
        {
            if (steerAction != null && steerAction.action != null)
            {
                steerAction.action.Enable();
                steerAction.action.performed += OnActionPerformed;
                steerAction.action.canceled += OnActionCanceled;
            }
        }

        private void OnDisable()
        {
            if (steerAction != null && steerAction.action != null)
            {
                steerAction.action.performed -= OnActionPerformed;
                steerAction.action.canceled -= OnActionCanceled;
            }

            if (IsSteerHeld)
            {
                IsSteerHeld = false;
                SteerCanceled?.Invoke();
            }
        }

        private void Update()
        {
            // If InputActionReference is configured, state is event-driven
            if (steerAction != null && steerAction.action != null)
            {
                return;
            }

            // Fallback: poll pointer (Mouse left button or Touch primary press)
            bool held = (Mouse.current != null && Mouse.current.leftButton.isPressed) ||
                        (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed);

            bool pressed = (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) ||
                           (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame);

            bool released = (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame) ||
                            (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame);

            IsSteerHeld = held;

            if (pressed)
            {
                SteerStarted?.Invoke();
            }

            if (released)
            {
                SteerCanceled?.Invoke();
            }
        }

        private void OnActionPerformed(InputAction.CallbackContext context)
        {
            IsSteerHeld = true;
            SteerStarted?.Invoke();
        }

        private void OnActionCanceled(InputAction.CallbackContext context)
        {
            IsSteerHeld = false;
            SteerCanceled?.Invoke();
        }
    }
}
