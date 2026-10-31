using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace DriftMaster.Player
{
    /// <summary>
    /// Reads and provides drift/steer input state and transitions for the player car.
    /// Decouples hardware input (mouse, touch, or InputAction) from car physics and audio.
    /// A press that starts on top of UI (buttons, panels) is ignored until it is released.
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

        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
        private bool pressStartedOverUi;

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

            pressStartedOverUi = false;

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

            if (pressed)
            {
                pressStartedOverUi = IsPointerOverUi();
            }

            // Swallow the whole press/hold/release cycle that began on UI.
            if (pressStartedOverUi)
            {
                if (released || !held) pressStartedOverUi = false;
                held = false;
                pressed = false;
                released = false;
            }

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
            if (IsPointerOverUi())
            {
                pressStartedOverUi = true;
                return;
            }

            IsSteerHeld = true;
            SteerStarted?.Invoke();
        }

        private void OnActionCanceled(InputAction.CallbackContext context)
        {
            if (pressStartedOverUi)
            {
                pressStartedOverUi = false;
                return;
            }

            IsSteerHeld = false;
            SteerCanceled?.Invoke();
        }

        /// <summary>
        /// Raycasts the EventSystem at the current pointer position. Done manually (instead of
        /// IsPointerOverGameObject) so it is correct on the very frame of the press, including touch.
        /// </summary>
        private bool IsPointerOverUi()
        {
            EventSystem es = EventSystem.current;
            if (es == null) return false;

            Vector2 position;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                position = Touchscreen.current.primaryTouch.position.ReadValue();
            else if (Mouse.current != null)
                position = Mouse.current.position.ReadValue();
            else
                return false;

            var data = new PointerEventData(es) { position = position };
            uiHits.Clear();
            es.RaycastAll(data, uiHits);
            return uiHits.Count > 0;
        }
    }
}
