using EventBus;
using Level;
using Player.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities;
namespace Player
{
    public class PlayerShipControls : ImprovedMonoBehaviour, PlayerControls.IShipControlsActions
    {
        #region Fields
        public Vector3 MovementVector { get; protected set; } = Vector3.zero;
        public event System.Action OnDampenersChanged;
        protected bool callbacksEnabled;

        #endregion

        #region Setup

        protected void OnEnable()
        {
            GameManager.PlayerDead = false;
            callbacksEnabled = false;
            MissionManager.TryGetInstance(true).ExecuteAction(EnableCallbacks, 1f);
            EventBus<PauseScreen.PauseEvent>.AddActions(OnPauseEvent);
        }

        protected void OnDisable()
        {
            EventBus<PauseScreen.PauseEvent>.RemoveActions(OnPauseEvent);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            DisableCallbacks();
            OnDampenersChanged = null;
        }
        #endregion

        #region Controls
        /// <summary>
        /// Delayed by 1 second to ensure smoother player spawning.
        /// </summary>
        public void EnableCallbacks()
        {
            GameManager.InputActions.ShipControls.AddCallbacks(this);
            callbacksEnabled = true;
        }

        public void DisableCallbacks()
        {
            callbacksEnabled = false;
            GameManager.InputActions.ShipControls.RemoveCallbacks(this);
        }

        public void OnPauseEvent(PauseScreen.PauseEvent pauseEvent)
        {
            if (pauseEvent.Paused)
            {
                DisableCallbacks();
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                EnableCallbacks();
            }
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MovementVector = context.ReadValue<Vector3>();
        }

        public void OnToggleDampeners(InputAction.CallbackContext context)
        {
            if (context.started) OnDampenersChanged?.Invoke();
        }
        #endregion
    }
}
