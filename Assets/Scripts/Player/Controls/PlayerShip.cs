using Level;
using Player.UI;
using UnityEngine;
using Utilities;
namespace Player
{
    [RequireComponent(typeof(PlayerShipControls))]
    public class PlayerShip : Ship
    {
        #region Fields
        [SerializeField] protected Transform shipBody;
        [SerializeField] protected GameObject missionFailureScreenPrefab;
        [SerializeField] protected PlayerShipControls shipControls;
        [SerializeField] protected PlayerCameraControls cameraControls;
        public override Vector3 forward => shipBody.forward;
        public override Vector3 right => shipBody.right;
        public override Vector3 up => shipBody.up;
        public bool CannotDie { get; set; } = false;
        #endregion

        #region Setup
        protected override void OnValidate()
        {
            base.OnValidate();
            if (shipControls == null) shipControls = Transform.GetOrAddComponent<PlayerShipControls>();
            if (cameraControls == null) cameraControls = Transform.GetComponentInChildren<PlayerCameraControls>();
        }

        protected override void OnEnable()
        {
            GameManager.PlayerDead = false;
            CannotDie = false;
            GameManager.Player = this;
            Dampeners = true;
            GlobalUpdater.RegisterFixedUpdate(PerformFixedUpdate);
            GlobalUpdater.RegisterUpdate(PerformUpdate);
            shipControls.OnDampenersChanged += ToggleDampeners;
            base.OnEnable();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GlobalUpdater.DeregisterFixedUpdate(PerformFixedUpdate);
            GlobalUpdater.DeregisterUpdate(PerformUpdate);
            if (IsDying)
            {
                //spawn mission failure screen
                GameManager.PlayerDead = true;
                Instantiate(missionFailureScreenPrefab, transform.position, transform.rotation);
            }
        }
        #endregion

        #region Functionality
        public void ToggleDampeners() => Dampeners = !Dampeners;

        public void PerformFixedUpdate(float deltaTime)
        {
            ApplyThrust(shipControls.MovementVector, deltaTime);
        }

        /// <summary>
        /// Rotates the ship body to match camera orientation if freelook is disabled.
        /// </summary>
        /// <param name="deltaTime"></param>
        public void PerformUpdate(float deltaTime)
        {
            if (!cameraControls.FreeLook && shipBody != null)
            {
                Quaternion previousRotation = shipBody.rotation;

                //rotate the ship body to match the rotation of the camera pivot
                shipBody.rotation = Quaternion.RotateTowards(shipBody.rotation, cameraControls.CameraPivot.rotation, deltaTime * RotationSpeed);

                Quaternion rotationDelta = (shipBody.rotation *
                    Quaternion.Inverse(previousRotation)).normalized;
                rotationDelta.ToAngleAxis(out float angleInDegrees, out Vector3 axis);
                if (angleInDegrees > 180f) angleInDegrees -= 360f;
                angularVelocity = axis * (angleInDegrees * Mathf.Deg2Rad) / deltaTime;
            }
        }

        public override void Die(ObjectDestroyed @event)
        {
            if (CannotDie) return;
            GameManager.Player = null;
            MissionManager.TryGetInstance(true).StopAllTimers();
            UISystem.ShowText(new(Vector3.zero, 5, "Mission failed!", Color.red));
            shipControls.DisableCallbacks();
            Soundtrack.FadeSoundtrack(GlobalConfig.MissionFailureEndDuration);
            base.Die(@event);
        }

        public void MissionFailed()
        {
            dying = true;
            gameObject.SetActive(false);
        }
        #endregion
    }
}
