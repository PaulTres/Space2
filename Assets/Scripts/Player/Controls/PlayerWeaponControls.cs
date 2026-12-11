using EventBus;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Weapons;
namespace Player
{
    public class PlayerWeaponControls : MonoBehaviour, PlayerControls.IWeaponsActions
    {
        /// <summary>
        /// The current weapon that is being selected.
        /// </summary>
        protected int currentWeaponIndex;
        /// <summary>
        /// Fires when a weapon is cycled. The first parameter is the old weapon index, the second is the new weapon index.
        /// </summary>
        public event System.Action<(int oldValue, int newValue)> OnWeaponsCycled = delegate { };
        [SerializeField] protected PlayerFireControl playerFireControl;
        [Tooltip("The list of fire controls that the player can cycle through. " +
            "The first one in the list is the default. " +
            "Leave AI fire controls out of this if you do not want the player to be able to use their weapons.")]
        [SerializeField] protected List<AIFireControl> fireControls = new();

        protected void OnValidate()
        {
            playerFireControl = GetComponentInChildren<PlayerFireControl>();
            fireControls = new(GetComponentsInChildren<AIFireControl>(true));
        }

        protected void OnEnable()
        {
            EventBus<PauseScreen.PauseEvent>.AddActions(OnPauseEvent);
            currentWeaponIndex = 0;
            fireControls[currentWeaponIndex].Substitute = playerFireControl;
            GameManager.InputActions.Weapons.SetCallbacks(this);
        }

        protected void OnDisable()
        {
            EventBus<PauseScreen.PauseEvent>.RemoveActions(OnPauseEvent);
            GameManager.InputActions.Weapons.RemoveCallbacks(this);
        }

        public void OnPauseEvent(PauseScreen.PauseEvent pauseEvent)
        {
            if (pauseEvent.Paused) GameManager.InputActions.Weapons.RemoveCallbacks(this);
            else GameManager.InputActions.Weapons.SetCallbacks(this);
        }

        public void OnCycle(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                var newValue = (currentWeaponIndex + 1) % (fireControls.Count);
                OnWeaponsCycled?.Invoke((currentWeaponIndex, newValue));
                fireControls[currentWeaponIndex].Substitute = null;
                fireControls[newValue].Substitute = playerFireControl;
                currentWeaponIndex = newValue;
                if (Application.isEditor) Debug.Log($"Cycled to weapon {currentWeaponIndex} ({fireControls[currentWeaponIndex].name})");
            }
        }

        public void OnShoot(InputAction.CallbackContext context)
        {
            playerFireControl.Firing = context.ReadValue<float>() > 0.5f;
        }

        public void OnFindTarget(InputAction.CallbackContext context)
        {
            if (context.started) playerFireControl.CycleTargets();
        }
    }
}
